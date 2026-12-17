using System.Globalization;

namespace PP_ERP.DTO.DocumentRunning
{
    /// <summary>
    /// แปลง FORMAT เป็นเลขที่จริง ใช้ทั้งตอนออกเลข (Infrastructure) และตัวอย่างในหน้าตั้งค่า (WEB)
    /// Tokens: {PREFIX} {BRANCH} {YYYY} {YY} {BYYYY} {BYY} {MM} {DD} {RUNNING}
    /// </summary>
    public static class DocumentNumberFormatter
    {
        public const string RunningToken = "{RUNNING}";
        public const int MaxRunningLength = 10;

        public static readonly IReadOnlyList<(string Token, string Description)> Tokens = new[]
        {
            ("{PREFIX}", "คำนำหน้า"),
            ("{BRANCH}", "รหัสสาขา"),
            ("{YYYY}", "ปี ค.ศ. 4 หลัก"),
            ("{YY}", "ปี ค.ศ. 2 หลัก"),
            ("{BYYYY}", "ปี พ.ศ. 4 หลัก"),
            ("{BYY}", "ปี พ.ศ. 2 หลัก"),
            ("{MM}", "เดือน"),
            ("{DD}", "วัน"),
            ("{RUNNING}", "เลขรัน (จำเป็น)"),
        };

        public static string GetPeriod(string resetType, DateTime documentDate)
        {
            return resetType switch
            {
                DocumentRunningResetTypes.Monthly => documentDate.ToString("yyyyMM", CultureInfo.InvariantCulture),
                DocumentRunningResetTypes.Yearly => documentDate.ToString("yyyy", CultureInfo.InvariantCulture),
                DocumentRunningResetTypes.Never => "ALL",
                _ => throw new InvalidOperationException($"Unknown document running reset type '{resetType}'.")
            };
        }

        public static string Format(string format, string? prefix, DateTime documentDate, int runningNo, int runningLength,
                                    string? branchCode = null)
        {
            if (!format.Contains(RunningToken, StringComparison.Ordinal))
            {
                throw new InvalidOperationException($"Document running format '{format}' must contain {RunningToken}.");
            }

            var inv = CultureInfo.InvariantCulture;
            var buddhistYear = documentDate.Year + 543;

            return format
                .Replace("{PREFIX}", prefix ?? string.Empty, StringComparison.Ordinal)
                .Replace("{BRANCH}", branchCode ?? string.Empty, StringComparison.Ordinal)
                .Replace("{BYYYY}", buddhistYear.ToString("0000", inv), StringComparison.Ordinal)
                .Replace("{BYY}", (buddhistYear % 100).ToString("00", inv), StringComparison.Ordinal)
                .Replace("{YYYY}", documentDate.ToString("yyyy", inv), StringComparison.Ordinal)
                .Replace("{YY}", documentDate.ToString("yy", inv), StringComparison.Ordinal)
                .Replace("{MM}", documentDate.ToString("MM", inv), StringComparison.Ordinal)
                .Replace("{DD}", documentDate.ToString("dd", inv), StringComparison.Ordinal)
                .Replace(RunningToken, runningNo.ToString(inv).PadLeft(Math.Max(runningLength, 1), '0'), StringComparison.Ordinal);
        }

        /// <summary>ตัวอย่างเลขที่ (เลขรัน 1) หรือ null ถ้า FORMAT ไม่ถูกต้อง</summary>
        public static string? TrySample(string? format, string? prefix, int runningLength, DateTime date, string? branchCode = "HQ")
        {
            if (string.IsNullOrWhiteSpace(format) || !format.Contains(RunningToken, StringComparison.Ordinal))
                return null;

            return Format(format, prefix, date, 1, Math.Clamp(runningLength, 1, MaxRunningLength), branchCode);
        }
    }
}
