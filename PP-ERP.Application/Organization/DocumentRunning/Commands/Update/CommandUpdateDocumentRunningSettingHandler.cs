using MediatR;
using PP_ERP.Application.Exceptions;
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
            data.RULES ??= new();
            DocumentRunningSettingHelper.Validate(data);

            var branchIds = data.RULES.Where(r => !r.ALL_BRANCHES).SelectMany(r => r.BRANCH_IDS).Distinct().ToList();
            if (branchIds.Count > 0)
            {
                var found = (await _unitOfWork.Branch.GetManyAsync(x => branchIds.Contains(x.BRANCH_ID) && !x.IS_DELETE, x => x.BRANCH_ID)).Count();
                if (found != branchIds.Count)
                    throw new ValidationException("ไม่พบสาขาที่เลือกบางรายการ");
            }

            var existing = (await _unitOfWork.DocumentRunningSetting.GetManyAsync(x => x.DOCUMENT_TYPE == type.DOCUMENT_TYPE && !x.IS_DELETE)).ToList();
            if (data.RULES.Any(r => r.RULE_ID > 0 && existing.All(e => e.DOCUMENT_RUNNING_SETTING_ID != r.RULE_ID)))
                throw new ValidationException("ไม่พบรูปแบบที่แก้ไข อาจถูกลบไปแล้ว กรุณาเปิดหน้านี้ใหม่");

            var now = DateTime.Now;
            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                // รูปแบบที่ถูกเอาออก: soft delete (ตัวนับเลขของรูปแบบนั้นยังอยู่ ไม่กระทบเลขที่ออกไปแล้ว)
                foreach (var removed in existing.Where(e => data.RULES.All(r => r.RULE_ID != e.DOCUMENT_RUNNING_SETTING_ID)))
                {
                    removed.IS_DELETE = true;
                    removed.IS_ACTIVE = false;
                    Touch(removed, now);
                    _unitOfWork.DocumentRunningSetting.Update(removed);
                    await SyncBranchesAsync(removed.DOCUMENT_RUNNING_SETTING_ID, new(), now);
                }

                for (var i = 0; i < data.RULES.Count; i++)
                {
                    var rule = data.RULES[i];
                    var entity = existing.FirstOrDefault(e => e.DOCUMENT_RUNNING_SETTING_ID == rule.RULE_ID);
                    var isNew = entity == null;
                    entity ??= new DOCUMENT_RUNNING_SETTING
                    {
                        DOCUMENT_TYPE = type.DOCUMENT_TYPE,
                        FORMAT = string.Empty,
                        RESET_TYPE = string.Empty,
                        IS_DELETE = false,
                        CREATED_BY_ID = _currentUser.USER_ID,
                        CREATED_DATE = now,
                        ROW_UN = Guid.NewGuid()
                    };

                    entity.IS_ACTIVE = data.IS_AUTO;
                    entity.ALL_BRANCHES = rule.ALL_BRANCHES;
                    entity.SORT_ORDER = i;
                    entity.PREFIX = string.IsNullOrWhiteSpace(rule.PREFIX) ? null : rule.PREFIX.Trim();
                    entity.FORMAT = rule.FORMAT.Trim();
                    entity.RUNNING_LENGTH = rule.RUNNING_LENGTH;
                    entity.RESET_TYPE = rule.RESET_TYPE;
                    Touch(entity, now);

                    if (isNew)
                        await _unitOfWork.DocumentRunningSetting.AddAsync(entity);
                    else
                        _unitOfWork.DocumentRunningSetting.Update(entity);

                    await _unitOfWork.SaveChangesAsync();
                    await SyncBranchesAsync(entity.DOCUMENT_RUNNING_SETTING_ID,
                        rule.ALL_BRANCHES ? new() : rule.BRANCH_IDS.Distinct().ToList(), now);
                }

                await _unitOfWork.SaveChangesAsync();
            });

            return await DocumentRunningSettingHelper.GetResultAsync(_unitOfWork, type);
        }

        private void Touch(DOCUMENT_RUNNING_SETTING entity, DateTime now)
        {
            entity.LAST_UPDATE_ID = _currentUser.USER_ID;
            entity.LAST_UPDATE_DATE = now;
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
