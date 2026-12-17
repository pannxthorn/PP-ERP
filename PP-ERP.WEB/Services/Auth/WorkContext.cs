using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using PP_ERP.DTO.Branch;
using PP_ERP.DTO.Company;
using PP_ERP.WEB.Services.Branch;
using PP_ERP.WEB.Services.Company;

namespace PP_ERP.WEB.Services.Auth
{
    /// <summary>
    /// The company + branch the user is working in (chosen in the topbar).
    /// Documents and running numbers are scoped per company/branch, so <see cref="Base.RestCommon"/>
    /// sends the selection (mirrored on <see cref="AuthSession"/>) to the API as the <c>X-Company-Id</c> / <c>X-Branch-Id</c> headers.
    /// Scoped = one per user circuit; the choice is kept in browser session storage so a refresh keeps it.
    /// </summary>
    public class WorkContext
    {
        public const string CompanyHeader = "X-Company-Id";
        public const string BranchHeader = "X-Branch-Id";

        private const string StorageKey = "pp_erp_work_context";

        private readonly ProtectedSessionStorage _storage;
        private readonly AuthSession _authSession;
        private readonly CompanyService _companyService;
        private readonly BranchService _branchService;

        private bool _initialized;
        private int? _initializedForUserId;

        public WorkContext(ProtectedSessionStorage storage, AuthSession authSession, CompanyService companyService, BranchService branchService)
        {
            _storage = storage;
            _authSession = authSession;
            _companyService = companyService;
            _branchService = branchService;
        }

        public IReadOnlyList<RESULT_COMPANY_DTO> Companies { get; private set; } = Array.Empty<RESULT_COMPANY_DTO>();
        public IReadOnlyList<RESULT_BRANCH_DTO> AllBranches { get; private set; } = Array.Empty<RESULT_BRANCH_DTO>();

        public int? CompanyId { get; private set; }
        public int? BranchId { get; private set; }

        public RESULT_COMPANY_DTO? Company => Companies.FirstOrDefault(x => x.COMPANY_ID == CompanyId);
        public RESULT_BRANCH_DTO? Branch => AllBranches.FirstOrDefault(x => x.BRANCH_ID == BranchId);

        /// <summary>Branches of the selected company, head office first.</summary>
        public IEnumerable<RESULT_BRANCH_DTO> Branches => BranchesOf(CompanyId);

        /// <summary>Bumped on every switch; <c>MainLayout</c> keys the page on it so the page reloads its data.</summary>
        public int Version { get; private set; }

        public event Action? OnChange;

        public IEnumerable<RESULT_BRANCH_DTO> BranchesOf(int? companyId) => AllBranches
            .Where(x => x.COMPANY_ID == companyId)
            .OrderByDescending(x => x.IS_HEADQUARTER)
            .ThenBy(x => x.BRANCH_CODE);

        /// <summary>
        /// Load companies/branches and restore the last choice (or the user's own company/branch from login).
        /// Call after <see cref="AuthSession.InitializeAsync"/>, from OnAfterRenderAsync.
        /// </summary>
        public async Task InitializeAsync()
        {
            // Same circuit, different sign-in: start over for the new user
            if (_initialized && _initializedForUserId == _authSession.UserId) return;
            _initialized = false;

            await ReloadOptionsAsync();

            (int? companyId, int? branchId) saved = (null, null);
            try
            {
                var result = await _storage.GetAsync<SavedContext>(StorageKey);
                if (result.Success && result.Value != null && result.Value.USER_ID == _authSession.UserId)
                {
                    saved = (result.Value.COMPANY_ID, result.Value.BRANCH_ID);
                }
            }
            catch (Exception)
            {
                // Corrupted value or key ring changed: fall back to the defaults
            }

            var companyId = saved.companyId ?? _authSession.CompanyId;
            var branchId = saved.companyId != null ? saved.branchId : _authSession.BranchId;
            _resolve(companyId, branchId);

            _initialized = true;
            _initializedForUserId = _authSession.UserId;
        }

        /// <summary>Re-read the company/branch lists (e.g. after a company or branch was added) and keep the choice valid.</summary>
        public async Task ReloadOptionsAsync()
        {
            var companies = await _companyService.GetAllCompany();
            var branches = await _branchService.GetAllBranch();

            Companies = (companies.IS_SUCCESS ? companies.DATA : null)?
                .Where(x => x.IS_ACTIVE && !x.IS_DELETE)
                .OrderBy(x => x.COMPANY_CODE)
                .ToList() ?? new List<RESULT_COMPANY_DTO>();

            AllBranches = (branches.IS_SUCCESS ? branches.DATA : null)?
                .Where(x => x.IS_ACTIVE && !x.IS_DELETE)
                .ToList() ?? new List<RESULT_BRANCH_DTO>();

            if (_initialized)
            {
                _resolve(CompanyId, BranchId);
                OnChange?.Invoke();
            }
        }

        /// <summary>Switch company/branch. Passing only a company picks its head office (or first) branch.</summary>
        public async Task SetAsync(int companyId, int? branchId = null)
        {
            _resolve(companyId, branchId);
            Version++;

            try
            {
                await _storage.SetAsync(StorageKey, new SavedContext
                {
                    USER_ID = _authSession.UserId,
                    COMPANY_ID = CompanyId,
                    BRANCH_ID = BranchId
                });
            }
            catch (Exception)
            {
                // Storage unavailable: the choice still holds for this circuit
            }

            OnChange?.Invoke();
        }

        /// <summary>Pick a valid company + branch, falling back to the first company and its head office.</summary>
        private void _resolve(int? companyId, int? branchId)
        {
            var company = Companies.FirstOrDefault(x => x.COMPANY_ID == companyId) ?? Companies.FirstOrDefault();
            CompanyId = company?.COMPANY_ID;

            var branches = BranchesOf(CompanyId).ToList();
            BranchId = (branches.FirstOrDefault(x => x.BRANCH_ID == branchId) ?? branches.FirstOrDefault())?.BRANCH_ID;

            // RestCommon reads these from AuthSession (WorkContext depends on RestCommon, so not the other way round)
            _authSession.WorkCompanyId = CompanyId;
            _authSession.WorkBranchId = BranchId;
        }

        private class SavedContext
        {
            public int? USER_ID { get; set; }
            public int? COMPANY_ID { get; set; }
            public int? BRANCH_ID { get; set; }
        }
    }
}
