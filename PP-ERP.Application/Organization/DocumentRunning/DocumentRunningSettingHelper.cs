using PP_ERP.Application.Exceptions;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.DocumentRunning;

namespace PP_ERP.Application.Organization.DocumentRunning
{
    /// <summary>
    /// รวมรูปแบบที่บันทึกไว้กับค่า default ใน DocumentRunningCatalog และตรวจข้อมูลก่อนบันทึก
    /// </summary>
    internal static class DocumentRunningSettingHelper
    {
        /// <summary>ความยาวสูงสุดของรหัส master data (VENDOR_CODE ฯลฯ เป็น nvarchar(50))</summary>
        public const int MaxNumberLength = 50;

        public const string OtherBranchesText = "สาขาอื่นทั้งหมด";

        public static async Task<List<RESULT_DOCUMENT_RUNNING_SETTING_DTO>> GetAllAsync(IUnitOfWork unitOfWork)
        {
            var rules = (await unitOfWork.DocumentRunningSetting.GetManyAsync(x => !x.IS_DELETE)).ToList();
            var branches = await GetBranchesAsync(unitOfWork, rules.Select(x => x.DOCUMENT_RUNNING_SETTING_ID).ToList());

            return DocumentRunningCatalog.Types
                .Select(t => ToResult(t, rules.Where(r => string.Equals(r.DOCUMENT_TYPE, t.DOCUMENT_TYPE, StringComparison.OrdinalIgnoreCase)).ToList(), branches))
                .ToList();
        }

        public static async Task<RESULT_DOCUMENT_RUNNING_SETTING_DTO> GetResultAsync(IUnitOfWork unitOfWork, DOCUMENT_RUNNING_TYPE_DTO type)
        {
            var rules = (await unitOfWork.DocumentRunningSetting.GetManyAsync(x => x.DOCUMENT_TYPE == type.DOCUMENT_TYPE && !x.IS_DELETE)).ToList();
            var branches = await GetBranchesAsync(unitOfWork, rules.Select(x => x.DOCUMENT_RUNNING_SETTING_ID).ToList());
            return ToResult(type, rules, branches);
        }

        /// <summary>สาขาที่เลือกไว้ของแต่ละรูปแบบ: SETTING_ID → (BRANCH_ID, ชื่อสาขา)</summary>
        private static async Task<Dictionary<int, List<(int Id, string Name)>>> GetBranchesAsync(IUnitOfWork unitOfWork, List<int> settingIds)
        {
            if (settingIds.Count == 0) return new();

            var rows = await unitOfWork.DocumentRunningSettingBranch.GetManyAsync(
                x => x.IS_ACTIVE && !x.IS_DELETE && settingIds.Contains(x.DOCUMENT_RUNNING_SETTING_ID),
                x => new { x.DOCUMENT_RUNNING_SETTING_ID, x.BRANCH_ID, x.BRANCH.BRANCH_NAME });

            return rows
                .GroupBy(x => x.DOCUMENT_RUNNING_SETTING_ID)
                .ToDictionary(g => g.Key, g => g.Select(x => (x.BRANCH_ID, x.BRANCH_NAME)).OrderBy(x => x.BRANCH_NAME).ToList());
        }

        public static RESULT_DOCUMENT_RUNNING_SETTING_DTO ToResult(DOCUMENT_RUNNING_TYPE_DTO type, List<DOCUMENT_RUNNING_SETTING> rules,
                                                                   Dictionary<int, List<(int Id, string Name)>> branches)
        {
            var result = new RESULT_DOCUMENT_RUNNING_SETTING_DTO
            {
                DOCUMENT_TYPE = type.DOCUMENT_TYPE,
                DOCUMENT_NAME = type.DOCUMENT_NAME,
                GROUP_NAME = type.GROUP_NAME,
                SCOPE = type.SCOPE,
                IS_CONFIGURED = rules.Count > 0,
                LAST_UPDATE_DATE = rules.Count > 0 ? rules.Max(x => x.LAST_UPDATE_DATE) : null
            };

            if (rules.Count == 0)
            {
                // ยังไม่เคยตั้งค่า: 1 รูปแบบ default ใช้กับทุกสาขา
                result.IS_AUTO = type.DEFAULT_IS_AUTO;
                result.RULES.Add(Rule(0, type.DEFAULT_PREFIX, type.DEFAULT_FORMAT, type.DEFAULT_RUNNING_LENGTH, type.DEFAULT_RESET_TYPE, true, new()));
                return result;
            }

            // ปิดทั้งเมนู = ทุกรูปแบบ IS_ACTIVE = false (ยังเก็บรูปแบบไว้)
            result.IS_AUTO = rules.Any(x => x.IS_ACTIVE);
            result.RULES = rules
                .OrderBy(x => x.ALL_BRANCHES).ThenBy(x => x.SORT_ORDER).ThenBy(x => x.DOCUMENT_RUNNING_SETTING_ID)
                .Select(x => Rule(x.DOCUMENT_RUNNING_SETTING_ID, x.PREFIX, x.FORMAT, x.RUNNING_LENGTH, x.RESET_TYPE, x.ALL_BRANCHES,
                                  branches.GetValueOrDefault(x.DOCUMENT_RUNNING_SETTING_ID) ?? new()))
                .ToList();
            return result;
        }

        private static RESULT_DOCUMENT_RUNNING_RULE_DTO Rule(int id, string? prefix, string format, int runningLength, string resetType,
                                                            bool allBranches, List<(int Id, string Name)> branches) => new()
        {
            RULE_ID = id,
            PREFIX = prefix,
            FORMAT = format,
            RUNNING_LENGTH = runningLength,
            RESET_TYPE = resetType,
            ALL_BRANCHES = allBranches,
            BRANCH_IDS = allBranches ? new() : branches.Select(b => b.Id).ToList(),
            BRANCH_NAMES = allBranches ? OtherBranchesText : (branches.Count > 0 ? string.Join(", ", branches.Select(b => b.Name)) : null),
            SAMPLE_NO = DocumentNumberFormatter.TrySample(format, prefix, runningLength, DateTime.Now)
        };

        public static void Validate(PARAM_DOCUMENT_RUNNING_SETTING_DTO data)
        {
            var rules = data.RULES ?? new();
            if (data.IS_AUTO && rules.Count == 0)
                throw new ValidationException("กรุณาเพิ่มรูปแบบเลขอย่างน้อย 1 รูปแบบ");

            if (rules.Count(r => r.ALL_BRANCHES) > 1)
                throw new ValidationException($"ตั้ง \"{OtherBranchesText}\" ได้แค่ 1 รูปแบบ");

            var seen = new HashSet<int>();
            for (var i = 0; i < rules.Count; i++)
            {
                var rule = rules[i];
                var label = $"รูปแบบที่ {i + 1}: ";
                ValidateRule(rule, label);

                if (rule.ALL_BRANCHES) continue;

                if (rule.BRANCH_IDS == null || rule.BRANCH_IDS.Count == 0)
                    throw new ValidationException(label + $"กรุณาเลือกสาขาอย่างน้อย 1 สาขา หรือเลือก \"{OtherBranchesText}\"");

                foreach (var branchId in rule.BRANCH_IDS.Distinct())
                {
                    if (!seen.Add(branchId))
                        throw new ValidationException(label + "มีสาขาที่ถูกเลือกไว้ในรูปแบบอื่นแล้ว 1 สาขาใช้ได้แค่ 1 รูปแบบ");
                }
            }
        }

        private static void ValidateRule(PARAM_DOCUMENT_RUNNING_RULE_DTO rule, string label)
        {
            var format = rule.FORMAT?.Trim();
            if (string.IsNullOrEmpty(format))
                throw new ValidationException(label + "กรุณาระบุรูปแบบ");

            if (!format.Contains(DocumentNumberFormatter.RunningToken, StringComparison.Ordinal))
                throw new ValidationException(label + $"รูปแบบต้องมี {DocumentNumberFormatter.RunningToken}");

            if (format.Length > 100)
                throw new ValidationException(label + "รูปแบบยาวได้ไม่เกิน 100 ตัวอักษร");

            if (rule.PREFIX?.Trim().Length > 20)
                throw new ValidationException(label + "คำนำหน้ายาวได้ไม่เกิน 20 ตัวอักษร");

            if (rule.RUNNING_LENGTH < 1 || rule.RUNNING_LENGTH > DocumentNumberFormatter.MaxRunningLength)
                throw new ValidationException(label + $"จำนวนหลักเลขรันต้องอยู่ระหว่าง 1 ถึง {DocumentNumberFormatter.MaxRunningLength}");

            if (!DocumentRunningResetTypes.All.Contains(rule.RESET_TYPE))
                throw new ValidationException(label + "รอบการรีเซ็ตไม่ถูกต้อง");

            var sample = DocumentNumberFormatter.Format(format, rule.PREFIX?.Trim(), DateTime.Now, 1, rule.RUNNING_LENGTH, "BRANCH");
            if (sample.Length > MaxNumberLength)
                throw new ValidationException(label + $"เลขที่ที่ได้ยาวเกิน {MaxNumberLength} ตัวอักษร ({sample})");
        }
    }
}
