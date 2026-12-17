using System.Globalization;
using Microsoft.EntityFrameworkCore;
using PP_ERP.Application.Common;
using PP_ERP.Application.Interfaces;
using PP_ERP.Domain.Entities;

namespace PP_ERP.Infrastructure.Services
{
    /// <summary>
    /// ออกเลขที่เอกสารจาก DOCUMENT_RUNNING โดยล็อกแถวด้วย UPDLOCK + HOLDLOCK ภายใน transaction
    /// เพื่อไม่ให้สอง request ได้เลขซ้ำกัน (รวมถึงกรณีที่ยังไม่มีแถวของงวดนั้น)
    /// </summary>
    public class DocumentNumberService : IDocumentNumberService
    {
        public const string DefaultFormat = "{PREFIX}{YY}{MM}-{RUNNING}";
        public const int DefaultRunningLength = 4;
        public const string DefaultResetType = DocumentRunningResetTypes.Monthly;
        private const string RunningToken = "{RUNNING}";

        private readonly ApplicationDbContext _context;

        public DocumentNumberService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> GenerateAsync(int companyId, int branchId, string documentType, DateTime documentDate, int userId,
                                                CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(documentType))
            {
                throw new ArgumentException("Document type is required.", nameof(documentType));
            }

            documentType = documentType.Trim().ToUpperInvariant();

            // ใช้ transaction ของผู้เรียกถ้ามี เพื่อให้เลขถูกจองพร้อมกับการบันทึกเอกสาร
            if (_context.Database.CurrentTransaction != null)
            {
                return await NextNumberAsync(companyId, branchId, documentType, documentDate, userId, cancellationToken);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            var documentNo = await NextNumberAsync(companyId, branchId, documentType, documentDate, userId, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return documentNo;
        }

        private async Task<string> NextNumberAsync(int companyId, int branchId, string documentType, DateTime documentDate, int userId,
                                                   CancellationToken cancellationToken)
        {
            // ค่าตั้งต้นของงวดใหม่ = งวดล่าสุดของ (บริษัท, สาขา, ประเภทเอกสาร) หรือค่า default
            var template = await _context.DOCUMENT_RUNNING
                .AsNoTracking()
                .Where(x => x.COMPANY_ID == companyId && x.BRANCH_ID == branchId && x.DOCUMENT_TYPE == documentType && !x.IS_DELETE)
                .OrderByDescending(x => x.DOCUMENT_RUNNING_ID)
                .Select(x => new { x.RESET_TYPE, x.PREFIX, x.FORMAT, x.RUNNING_LENGTH })
                .FirstOrDefaultAsync(cancellationToken);

            var resetType = template?.RESET_TYPE ?? DefaultResetType;
            var period = GetPeriod(resetType, documentDate);

            // UPDLOCK + HOLDLOCK: ล็อกแถว (หรือช่วง key ถ้ายังไม่มีแถว) จนจบ transaction
            var running = await _context.DOCUMENT_RUNNING
                .FromSql($@"SELECT * FROM DOCUMENT_RUNNING WITH (UPDLOCK, HOLDLOCK, ROWLOCK)
                            WHERE COMPANY_ID = {companyId} AND BRANCH_ID = {branchId}
                              AND DOCUMENT_TYPE = {documentType} AND PERIOD = {period}")
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellationToken);

            var now = DateTime.Now;
            string? prefix;
            string format;
            int runningLength;
            int runningNo;

            if (running != null)
            {
                if (!running.IS_ACTIVE || running.IS_DELETE)
                {
                    throw new InvalidOperationException(
                        $"Document running for {documentType} period {period} is inactive.");
                }

                prefix = running.PREFIX;
                format = running.FORMAT;
                runningLength = running.RUNNING_LENGTH;
                runningNo = running.LAST_RUNNING_NO + 1;

                await _context.DOCUMENT_RUNNING
                    .Where(x => x.DOCUMENT_RUNNING_ID == running.DOCUMENT_RUNNING_ID)
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(x => x.LAST_RUNNING_NO, runningNo)
                        .SetProperty(x => x.LAST_UPDATE_ID, userId)
                        .SetProperty(x => x.LAST_UPDATE_DATE, now), cancellationToken);
            }
            else
            {
                prefix = template != null ? template.PREFIX : documentType;
                format = template?.FORMAT ?? DefaultFormat;
                runningLength = template?.RUNNING_LENGTH ?? DefaultRunningLength;
                runningNo = 1;

                // ใช้ SQL ตรง ๆ แทน Add + SaveChanges เพื่อไม่ flush entity อื่นที่ผู้เรียก track ไว้
                await _context.Database.ExecuteSqlAsync($@"
                    INSERT INTO DOCUMENT_RUNNING
                        (COMPANY_ID, BRANCH_ID, DOCUMENT_TYPE, PERIOD, RESET_TYPE, PREFIX, FORMAT, RUNNING_LENGTH, LAST_RUNNING_NO,
                         IS_ACTIVE, IS_DELETE, CREATED_BY_ID, CREATED_DATE, LAST_UPDATE_ID, LAST_UPDATE_DATE)
                    VALUES
                        ({companyId}, {branchId}, {documentType}, {period}, {resetType}, {prefix}, {format}, {runningLength}, {runningNo},
                         1, 0, {userId}, {now}, {userId}, {now})", cancellationToken);
            }

            string? branchCode = null;
            if (format.Contains("{BRANCH}", StringComparison.Ordinal))
            {
                branchCode = await _context.BRANCH
                    .AsNoTracking()
                    .Where(x => x.BRANCH_ID == branchId)
                    .Select(x => x.BRANCH_CODE)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            return FormatNumber(format, prefix, documentDate, runningNo, runningLength, branchCode);
        }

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

        /// <summary>
        /// Tokens: {PREFIX} {BRANCH} {YYYY} {YY} {MM} {DD} {RUNNING}
        /// และปี พ.ศ. {BYYYY} {BYY}
        /// </summary>
        public static string FormatNumber(string format, string? prefix, DateTime documentDate, int runningNo, int runningLength,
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
    }
}
