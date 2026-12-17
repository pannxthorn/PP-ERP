using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PP_ERP.Application.Interfaces;
using PP_ERP.DTO.DocumentRunning;

namespace PP_ERP.Infrastructure.Services
{
    /// <summary>
    /// ออกเลขที่เอกสารจาก DOCUMENT_RUNNING โดยล็อกแถวด้วย UPDLOCK + HOLDLOCK ภายใน transaction
    /// เพื่อไม่ให้สอง request ได้เลขซ้ำกัน (รวมถึงกรณีที่ยังไม่มีแถวของงวดนั้น)
    /// รูปแบบเลขอ่านจาก DOCUMENT_RUNNING_SETTING ทุกครั้ง แก้รูปแบบแล้วมีผลกับเลขถัดไปทันที
    /// </summary>
    public class DocumentNumberService : IDocumentNumberService
    {
        public const string DefaultFormat = DocumentRunningCatalog.DefaultDocumentFormat;
        public const int DefaultRunningLength = 4;
        public const string DefaultResetType = DocumentRunningResetTypes.Monthly;

        private readonly ApplicationDbContext _context;

        public DocumentNumberService(ApplicationDbContext context)
        {
            _context = context;
        }

        public Task<string> GenerateAsync(int companyId, int branchId, string documentType, DateTime documentDate, int userId,
                                          CancellationToken cancellationToken = default)
            => GenerateCoreAsync(companyId, branchId, documentType, documentDate, userId, cancellationToken);

        public Task<string> GenerateAsync(string documentType, DateTime documentDate, int userId,
                                          CancellationToken cancellationToken = default)
            => GenerateCoreAsync(null, null, documentType, documentDate, userId, cancellationToken);

        public async Task<bool> IsAutoAsync(string documentType, int? branchId, CancellationToken cancellationToken = default)
        {
            documentType = Normalize(documentType);

            var saved = await _context.DOCUMENT_RUNNING_SETTING
                .AsNoTracking()
                .Where(x => x.DOCUMENT_TYPE == documentType && !x.IS_DELETE)
                .Select(x => new
                {
                    x.IS_AUTO,
                    x.ALL_BRANCHES,
                    HasBranch = branchId != null && x.BRANCHES.Any(b => b.BRANCH_ID == branchId && b.IS_ACTIVE && !b.IS_DELETE)
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (saved == null)
                return DocumentRunningCatalog.Find(documentType)?.DEFAULT_IS_AUTO ?? true;

            return saved.IS_AUTO && (saved.ALL_BRANCHES || saved.HasBranch);
        }

        private async Task<string> GenerateCoreAsync(int? companyId, int? branchId, string documentType, DateTime documentDate, int userId,
                                                     CancellationToken cancellationToken)
        {
            documentType = Normalize(documentType);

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

        private static string Normalize(string documentType)
        {
            if (string.IsNullOrWhiteSpace(documentType))
            {
                throw new ArgumentException("Document type is required.", nameof(documentType));
            }

            return documentType.Trim().ToUpperInvariant();
        }

        private sealed record Setting(bool IsAuto, string? Prefix, string Format, int RunningLength, string ResetType);

        /// <summary>ค่าที่บันทึกไว้ใน DOCUMENT_RUNNING_SETTING หรือค่า default ของประเภทนั้น</summary>
        private async Task<Setting> GetSettingAsync(string documentType, CancellationToken cancellationToken)
        {
            var saved = await _context.DOCUMENT_RUNNING_SETTING
                .AsNoTracking()
                .Where(x => x.DOCUMENT_TYPE == documentType && !x.IS_DELETE)
                .Select(x => new Setting(x.IS_AUTO, x.PREFIX, x.FORMAT, x.RUNNING_LENGTH, x.RESET_TYPE))
                .FirstOrDefaultAsync(cancellationToken);
            if (saved != null) return saved;

            var type = DocumentRunningCatalog.Find(documentType);
            return type != null
                ? new Setting(type.DEFAULT_IS_AUTO, type.DEFAULT_PREFIX, type.DEFAULT_FORMAT, type.DEFAULT_RUNNING_LENGTH, type.DEFAULT_RESET_TYPE)
                : new Setting(true, documentType, DefaultFormat, DefaultRunningLength, DefaultResetType);
        }

        private async Task<string> NextNumberAsync(int? companyId, int? branchId, string documentType, DateTime documentDate, int userId,
                                                   CancellationToken cancellationToken)
        {
            var setting = await GetSettingAsync(documentType, cancellationToken);
            var period = DocumentNumberFormatter.GetPeriod(setting.ResetType, documentDate);

            // UPDLOCK + HOLDLOCK: ล็อกแถว (หรือช่วง key ถ้ายังไม่มีแถว) จนจบ transaction
            var query = companyId.HasValue
                ? _context.DOCUMENT_RUNNING.FromSql($@"SELECT * FROM DOCUMENT_RUNNING WITH (UPDLOCK, HOLDLOCK, ROWLOCK)
                            WHERE COMPANY_ID = {companyId.Value} AND BRANCH_ID = {branchId!.Value}
                              AND DOCUMENT_TYPE = {documentType} AND PERIOD = {period}")
                : _context.DOCUMENT_RUNNING.FromSql($@"SELECT * FROM DOCUMENT_RUNNING WITH (UPDLOCK, HOLDLOCK, ROWLOCK)
                            WHERE COMPANY_ID IS NULL AND BRANCH_ID IS NULL
                              AND DOCUMENT_TYPE = {documentType} AND PERIOD = {period}");

            var running = await query.AsNoTracking().FirstOrDefaultAsync(cancellationToken);

            var now = DateTime.Now;
            int runningNo;

            if (running != null)
            {
                if (!running.IS_ACTIVE || running.IS_DELETE)
                {
                    throw new InvalidOperationException(
                        $"Document running for {documentType} period {period} is inactive.");
                }

                runningNo = running.LAST_RUNNING_NO + 1;

                await _context.DOCUMENT_RUNNING
                    .Where(x => x.DOCUMENT_RUNNING_ID == running.DOCUMENT_RUNNING_ID)
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(x => x.LAST_RUNNING_NO, runningNo)
                        .SetProperty(x => x.PREFIX, setting.Prefix)
                        .SetProperty(x => x.FORMAT, setting.Format)
                        .SetProperty(x => x.RUNNING_LENGTH, setting.RunningLength)
                        .SetProperty(x => x.LAST_UPDATE_ID, userId)
                        .SetProperty(x => x.LAST_UPDATE_DATE, now), cancellationToken);
            }
            else
            {
                runningNo = 1;

                var companyParam = new SqlParameter("@companyId", SqlDbType.Int) { Value = (object?)companyId ?? DBNull.Value };
                var branchParam = new SqlParameter("@branchId", SqlDbType.Int) { Value = (object?)branchId ?? DBNull.Value };

                // ใช้ SQL ตรง ๆ แทน Add + SaveChanges เพื่อไม่ flush entity อื่นที่ผู้เรียก track ไว้
                await _context.Database.ExecuteSqlAsync($@"
                    INSERT INTO DOCUMENT_RUNNING
                        (COMPANY_ID, BRANCH_ID, DOCUMENT_TYPE, PERIOD, RESET_TYPE, PREFIX, FORMAT, RUNNING_LENGTH, LAST_RUNNING_NO,
                         IS_ACTIVE, IS_DELETE, CREATED_BY_ID, CREATED_DATE, LAST_UPDATE_ID, LAST_UPDATE_DATE)
                    VALUES
                        ({companyParam}, {branchParam}, {documentType}, {period}, {setting.ResetType}, {setting.Prefix}, {setting.Format},
                         {setting.RunningLength}, {runningNo}, 1, 0, {userId}, {now}, {userId}, {now})", cancellationToken);
            }

            string? branchCode = null;
            if (branchId.HasValue && setting.Format.Contains("{BRANCH}", StringComparison.Ordinal))
            {
                branchCode = await _context.BRANCH
                    .AsNoTracking()
                    .Where(x => x.BRANCH_ID == branchId.Value)
                    .Select(x => x.BRANCH_CODE)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            return DocumentNumberFormatter.Format(setting.Format, setting.Prefix, documentDate, runningNo, setting.RunningLength, branchCode);
        }

        public static string GetPeriod(string resetType, DateTime documentDate)
            => DocumentNumberFormatter.GetPeriod(resetType, documentDate);

        public static string FormatNumber(string format, string? prefix, DateTime documentDate, int runningNo, int runningLength,
                                          string? branchCode = null)
            => DocumentNumberFormatter.Format(format, prefix, documentDate, runningNo, runningLength, branchCode);
    }
}
