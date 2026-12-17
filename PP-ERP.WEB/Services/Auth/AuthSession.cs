using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using PP_ERP.DTO.Auth;

namespace PP_ERP.WEB.Services.Auth
{
    /// <summary>
    /// Holds the signed-in user's JWT for the current Blazor circuit and keeps it in
    /// encrypted browser session storage so a page refresh does not log the user out.
    /// </summary>
    public class AuthSession
    {
        private const string StorageKey = "pp_erp_auth";

        private readonly ProtectedSessionStorage _storage;
        private readonly NavigationManager _navigation;

        private RESULT_LOGIN_DTO? _current;
        private bool _initialized;

        public AuthSession(ProtectedSessionStorage storage, NavigationManager navigation)
        {
            _storage = storage;
            _navigation = navigation;
        }

        public bool IsAuthenticated =>
            _current != null
            && !string.IsNullOrEmpty(_current.ACCESS_TOKEN)
            && _current.EXPIRES_AT.ToUniversalTime() > DateTime.UtcNow;

        public string? AccessToken => IsAuthenticated ? _current!.ACCESS_TOKEN : null;
        public string? Username => _current?.USERNAME;
        public int? UserId => _current?.USER_ID;

        /// <summary>The user's own company/branch from login (default for the topbar selector).</summary>
        public int? CompanyId => _current?.COMPANY_ID;
        public int? BranchId => _current?.BRANCH_ID;

        /// <summary>Company/branch chosen in the topbar (set by <see cref="WorkContext"/>); sent to the API on every call.</summary>
        public int? WorkCompanyId { get; internal set; }
        public int? WorkBranchId { get; internal set; }

        /// <summary>Load the session from browser storage. Call from OnAfterRenderAsync (JS interop is unavailable while prerendering).</summary>
        public async Task InitializeAsync()
        {
            if (_initialized) return;

            try
            {
                var result = await _storage.GetAsync<RESULT_LOGIN_DTO>(StorageKey);
                _current = result.Success ? result.Value : null;
            }
            catch (Exception)
            {
                // Corrupted value or key ring changed: start signed out
                _current = null;
            }

            _initialized = true;
        }

        public async Task SignInAsync(RESULT_LOGIN_DTO login)
        {
            _current = login;
            _initialized = true;
            await _storage.SetAsync(StorageKey, login);
        }

        public async Task SignOutAsync(bool redirectToLogin = true)
        {
            _current = null;
            WorkCompanyId = null;
            WorkBranchId = null;
            _initialized = true;

            try
            {
                await _storage.DeleteAsync(StorageKey);
            }
            catch (Exception)
            {
                // Ignore: storage may be unavailable if the circuit is shutting down
            }

            if (redirectToLogin)
            {
                _navigation.NavigateTo(BuildLoginUrl());
            }
        }

        public string BuildLoginUrl()
        {
            var relative = _navigation.ToBaseRelativePath(_navigation.Uri);
            if (string.IsNullOrEmpty(relative) || relative.StartsWith("login", StringComparison.OrdinalIgnoreCase))
            {
                return "login";
            }

            return $"login?returnUrl={Uri.EscapeDataString(relative)}";
        }
    }
}
