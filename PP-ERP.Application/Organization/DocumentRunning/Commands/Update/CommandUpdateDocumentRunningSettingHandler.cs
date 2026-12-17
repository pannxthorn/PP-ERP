using PP_ERP.Application.Exceptions;
using MediatR;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.DocumentRunning;

namespace PP_ERP.Application.Organization.DocumentRunning
{
    public class CommandUpdateDocumentRunningSettingHandler : IRequestHandler<CommandUpdateDocumentRunningSetting, RESULT_DOCUMENT_RUNNING_SETTING_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CommandUpdateDocumentRunningSettingHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<RESULT_DOCUMENT_RUNNING_SETTING_DTO?> Handle(CommandUpdateDocumentRunningSetting request, CancellationToken cancellationToken)
        {
            var type = DocumentRunningCatalog.Find(request.DOCUMENT_TYPE);
            if (type == null) return null;

            var data = request.Data;
            DocumentRunningSettingHelper.Validate(type, data);

            var branchIds = data.ALL_BRANCHES ? new List<int>() : (data.BRANCH_IDS ?? new()).Distinct().ToList();
            if (branchIds.Count > 0)
            {
                var found = (await _unitOfWork.Branch.GetManyAsync(x => branchIds.Contains(x.BRANCH_ID) && !x.IS_DELETE, x => x.BRANCH_ID)).Count();
                if (found != branchIds.Count)
                    throw new ValidationException("ไม่พบสาขาที่เลือกบางรายการ");
            }

            var now = DateTime.Now;
            var entity = await _unitOfWork.DocumentRunningSetting.GetAsync(x => x.DOCUMENT_TYPE == type.DOCUMENT_TYPE && !x.IS_DELETE);
            var isNew = entity == null;
            entity ??= new DOCUMENT_RUNNING_SETTING
            {
                DOCUMENT_TYPE = type.DOCUMENT_TYPE,
                FORMAT = string.Empty,
                RESET_TYPE = string.Empty,
                IS_ACTIVE = true,
                IS_DELETE = false,
                CREATED_BY_ID = _currentUser.USER_ID,
                CREATED_DATE = now,
                ROW_UN = Guid.NewGuid()
            };

            entity.IS_AUTO = data.IS_AUTO;
            entity.ALL_BRANCHES = data.ALL_BRANCHES;
            entity.PREFIX = string.IsNullOrWhiteSpace(data.PREFIX) ? null : data.PREFIX.Trim();
            entity.FORMAT = data.FORMAT.Trim();
            entity.RUNNING_LENGTH = data.RUNNING_LENGTH;
            entity.RESET_TYPE = data.RESET_TYPE;
            entity.LAST_UPDATE_ID = _currentUser.USER_ID;
            entity.LAST_UPDATE_DATE = now;

            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                if (isNew)
                    await _unitOfWork.DocumentRunningSetting.AddAsync(entity);
                else
                    _unitOfWork.DocumentRunningSetting.Update(entity);

                await _unitOfWork.SaveChangesAsync();
                await SyncBranchesAsync(entity.DOCUMENT_RUNNING_SETTING_ID, branchIds, now);
            });

            return await DocumentRunningSettingHelper.GetResultAsync(_unitOfWork, type);
        }

        /// <summary>เปิด/ปิดแถวสาขาตามที่เลือก (soft delete / reactivate ไม่ insert ซ้ำ เพราะมี unique index)</summary>
        private async Task SyncBranchesAsync(int settingId, List<int> branchIds, DateTime now)
        {
            var existing = (await _unitOfWork.DocumentRunningSettingBranch.GetManyAsync(x => x.DOCUMENT_RUNNING_SETTING_ID == settingId)).ToList();

            foreach (var row in existing)
            {
                var keep = branchIds.Contains(row.BRANCH_ID);
                if (keep == (row.IS_ACTIVE && !row.IS_DELETE)) continue;

                row.IS_ACTIVE = keep;
                row.IS_DELETE = !keep;
                row.LAST_UPDATE_ID = _currentUser.USER_ID;
                row.LAST_UPDATE_DATE = now;
                _unitOfWork.DocumentRunningSettingBranch.Update(row);
            }

            foreach (var branchId in branchIds.Where(id => existing.All(x => x.BRANCH_ID != id)))
            {
                await _unitOfWork.DocumentRunningSettingBranch.AddAsync(new DOCUMENT_RUNNING_SETTING_BRANCH
                {
                    DOCUMENT_RUNNING_SETTING_ID = settingId,
                    BRANCH_ID = branchId,
                    IS_ACTIVE = true,
                    IS_DELETE = false,
                    CREATED_BY_ID = _currentUser.USER_ID,
                    CREATED_DATE = now,
                    LAST_UPDATE_ID = _currentUser.USER_ID,
                    LAST_UPDATE_DATE = now,
                    ROW_UN = Guid.NewGuid()
                });
            }

            await _unitOfWork.SaveChangesAsync();
        }
    }
}
