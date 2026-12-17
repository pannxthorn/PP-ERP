using PP_ERP.Application.Exceptions;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.DocumentRunning;

namespace PP_ERP.Application.Organization.DocumentRunning
{
    /// <summary>
    /// รวมค่าที่บันทึกไว้กับค่า default ใน DocumentRunningCatalog และตรวจข้อมูลก่อนบันทึก
    /// </summary>
    internal static class DocumentRunningSettingHelper
    {
        /// <summary>ความยาวสูงสุดของรหัส master data (VENDOR_CODE ฯลฯ เป็น nvarchar(50))</summary>
        public const int MaxNumberLength = 50;

        public static async Task<List<RESULT_DOCUMENT_RUNNING_SETTING_DTO>> GetAllAsync(IUnitOfWork unitOfWork)
        {
            var saved = (await unitOfWork.DocumentRunningSetting.GetManyAsync(x => !x.IS_DELETE))
                .ToDictionary(x => x.DOCUMENT_TYPE, StringComparer.OrdinalIgnoreCase);
            var branches = await GetBranchesAsync(unitOfWork);

            return DocumentRunningCatalog.Types
                .Select(t => ToResult(t, saved.GetValueOrDefault(t.DOCUMENT_TYPE), branches))
                .ToList();
        }

        public static async Task<RESULT_DOCUMENT_RUNNING_SETTING_DTO> GetResultAsync(IUnitOfWork unitOfWork, DOCUMENT_RUNNING_TYPE_DTO type)
        {
            var saved = await unitOfWork.DocumentRunningSetting.GetAsync(x => x.DOCUMENT_TYPE == type.DOCUMENT_TYPE && !x.IS_DELETE);
            return ToResult(type, saved, saved == null ? new() : await GetBranchesAsync(unitOfWork, saved.DOCUMENT_RUNNING_SETTING_ID));
        }

        /// <summary>สาขาที่เลือกไว้ของแต่ละ setting: SETTING_ID → (BRANCH_ID, ชื่อสาขา)</summary>
        private static async Task<Dictionary<int, List<(int Id, string Name)>>> GetBranchesAsync(IUnitOfWork unitOfWork, int? settingId = null)
        {
            var rows = await unitOfWork.DocumentRunningSettingBranch.GetManyAsync(
                x => x.IS_ACTIVE && !x.IS_DELETE && (settingId == null || x.DOCUMENT_RUNNING_SETTING_ID == settingId),
                x => new { x.DOCUMENT_RUNNING_SETTING_ID, x.BRANCH_ID, x.BRANCH.BRANCH_NAME });

            return rows
                .GroupBy(x => x.DOCUMENT_RUNNING_SETTING_ID)
                .ToDictionary(g => g.Key, g => g.Select(x => (x.BRANCH_ID, x.BRANCH_NAME)).OrderBy(x => x.BRANCH_NAME).ToList());
        }

        public static RESULT_DOCUMENT_RUNNING_SETTING_DTO ToResult(DOCUMENT_RUNNING_TYPE_DTO type, DOCUMENT_RUNNING_SETTING? saved,
                                                                   Dictionary<int, List<(int Id, string Name)>> branches)
        {
            var selected = saved != null ? branches.GetValueOrDefault(saved.DOCUMENT_RUNNING_SETTING_ID) ?? new() : new();
            var result = new RESULT_DOCUMENT_RUNNING_SETTING_DTO
            {
                DOCUMENT_TYPE = type.DOCUMENT_TYPE,
                DOCUMENT_NAME = type.DOCUMENT_NAME,
                GROUP_NAME = type.GROUP_NAME,
                SCOPE = type.SCOPE,
                IS_AUTO = saved?.IS_AUTO ?? type.DEFAULT_IS_AUTO,
                ALL_BRANCHES = saved?.ALL_BRANCHES ?? true,
                BRANCH_IDS = selected.Select(x => x.Id).ToList(),
                BRANCH_NAMES = selected.Count > 0 ? string.Join(", ", selected.Select(x => x.Name)) : null,
                PREFIX = saved != null ? saved.PREFIX : type.DEFAULT_PREFIX,
                FORMAT = saved?.FORMAT ?? type.DEFAULT_FORMAT,
                RUNNING_LENGTH = saved?.RUNNING_LENGTH ?? type.DEFAULT_RUNNING_LENGTH,
                RESET_TYPE = saved?.RESET_TYPE ?? type.DEFAULT_RESET_TYPE,
                IS_CONFIGURED = saved != null,
                LAST_UPDATE_DATE = saved?.LAST_UPDATE_DATE
            };
            result.SAMPLE_NO = DocumentNumberFormatter.TrySample(result.FORMAT, result.PREFIX, result.RUNNING_LENGTH, DateTime.Now);
            return result;
        }

        public static void Validate(DOCUMENT_RUNNING_TYPE_DTO type, PARAM_DOCUMENT_RUNNING_SETTING_DTO data)
        {
            var format = data.FORMAT?.Trim();
            if (string.IsNullOrEmpty(format))
                throw new ValidationException("กรุณาระบุ FORMAT");

            if (!format.Contains(DocumentNumberFormatter.RunningToken, StringComparison.Ordinal))
                throw new ValidationException($"FORMAT ต้องมี {DocumentNumberFormatter.RunningToken}");

            if (format.Length > 100)
                throw new ValidationException("FORMAT ยาวได้ไม่เกิน 100 ตัวอักษร");

            if (data.PREFIX?.Trim().Length > 20)
                throw new ValidationException("PREFIX ยาวได้ไม่เกิน 20 ตัวอักษร");

            if (data.RUNNING_LENGTH < 1 || data.RUNNING_LENGTH > DocumentNumberFormatter.MaxRunningLength)
                throw new ValidationException($"จำนวนหลักเลขรันต้องอยู่ระหว่าง 1 ถึง {DocumentNumberFormatter.MaxRunningLength}");

            if (!DocumentRunningResetTypes.All.Contains(data.RESET_TYPE))
                throw new ValidationException("รอบการรีเซ็ตไม่ถูกต้อง");

            if (type.SCOPE == DocumentRunningScopes.Global && format.Contains("{BRANCH}", StringComparison.Ordinal))
                throw new ValidationException("รหัส master data ใช้ร่วมทุกสาขา จึงใช้ {BRANCH} ไม่ได้");

            if (data.IS_AUTO && !data.ALL_BRANCHES && (data.BRANCH_IDS == null || data.BRANCH_IDS.Count == 0))
                throw new ValidationException("กรุณาเลือกสาขาที่ใช้เลขที่อัตโนมัติอย่างน้อย 1 สาขา หรือเลือก \"ทุกสาขา\"");

            var sample = DocumentNumberFormatter.Format(format, data.PREFIX?.Trim(), DateTime.Now, 1, data.RUNNING_LENGTH, "BRANCH");
            if (sample.Length > MaxNumberLength)
                throw new ValidationException($"เลขที่ที่ได้ยาวเกิน {MaxNumberLength} ตัวอักษร ({sample})");
        }
    }
}
