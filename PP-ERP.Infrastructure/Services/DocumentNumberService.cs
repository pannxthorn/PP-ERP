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
    /// <para>
    /// รูปแบบเลขมาจาก DOCUMENT_RUNNING_SETTING: 1 ประเภทมีได้หลายรูปแบบ แต่ละรูปแบบเลือกสาขา
    /// สาขาใช้รูปแบบที่เลือกสาขานั้นไว้ ถ้าไม่มีใช้รูปแบบ "สาขาอื่นทั้งหมด" ถ้าไม่มีอีก = ไม่ใช้เลขอัตโนมัติ
    /// </para>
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

        public Task<string> GenerateAsync(string documentType, int? branchId, DateTime documentDate, int userId,
                                          CancellationToken cancellationToken = default)
            => GenerateCoreAsync(null, branchId, documentType, documentDate, userId, cancellationToken);

        public async Task<bool> IsAutoAsync(string documentType, int? branchId, CancellationToken cancellationToken = default)
        {
            var rule = await ResolveRuleAsync(Normalize(documentType), branchId, cancellationToken);
            return rule.IsAuto;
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

        /// <param name="RuleId">DOCUMENT_RUNNING_SETTING_ID หรือ null เมื่อใช้ค่า default ที่ยังไม่ได้บันทึก</param>
        private sealed record Rule(bool IsAuto, int? RuleId, string? Prefix, string Format, int RunningLength, string ResetType);

        /// <summary>รูปแบบที่ใช้กับสาขานี้ (หรือค่า default ของประเภทถ้ายังไม่ได้ตั้งค่า)</summary>
        private async Task<Rule> ResolveRuleAsync(string documentType, int? branchId, CancellationToken cancellationToken)
        {
            var rules = await _context.DOCUMENT_RUNNING_SETTING
                .AsNoTracking()
                .Where(x => x.DOCUMENT_TYPE == documentType && !x.IS_DELETE)
                .Select(x => new
                {
                    x.DOCUMENT_RUNNING_SETTING_ID,
                    x.IS_ACTIVE,
                    x.ALL_BRANCHES,
                    x.SORT_ORDER,
                    x.PREFIX,
                    x.FORMAT,
                    x.RUNNING_LENGTH,
                    x.RESET_TYPE,
                    HasBranch = branchId != null && x.BRANCHES.Any(b => b.BRANCH_ID == branchId && b.IS_ACTIVE && !b.IS_DELETE)
                })
                .ToListAsync(cancellationToken);

            if (rules.Count == 0)
            {
                var type = DocumentRunningCatalog.Find(documentType);
                return type != null
                    ? new Rule(type.DEFAULT_IS_AUTO, null, type.DEFAULT_PREFIX, type.DEFAULT_FORMAT, type.DEFAULT_RUNNING_LENGTH, type.DEFAULT_RESET_TYPE)
                    : new Rule(true, null, documentType, DefaultFormat, DefaultRunningLength, DefaultResetType);
            }

            // รูปแบบที่เลือกสาขานี้ไว้ก่อน แล้วค่อย "สาขาอื่นทั้งหมด"
            var match = rules
                .Where(x => x.IS_ACTIVE && (x.HasBranch || x.ALL_BRANCHES))
                .OrderBy(x => x.ALL_BRANCHES).ThenBy(x => x.SORT_ORDER)
                .FirstOrDefault();
            if (match != null)
                return new Rule(true, match.DOCUMENT_RUNNING_SETTING_ID, match.PREFIX, match.FORMAT, match.RUNNING_LENGTH, match.RESET_TYPE);

            // สาขานี้พิมพ์เอง ถ้ายังถูกเรียกให้ออกเลข ใช้รูปแบบแรกที่ตั้งไว้
            var first = rules.OrderBy(x => x.ALL_BRANCHES).ThenBy(x => x.SORT_ORDER).First();
            return new Rule(false, first.DOCUMENT_RUNNING_SETTING_ID, first.PREFIX, first.FORMAT, first.RUNNING_LENGTH, first.RESET_TYPE);
        }

        private async Task<string> NextNumberAsync(int? companyId, int? branchId, string documentType, DateTime documentDate, int userId,
                                                   CancellationToken cancellationToken)
        {
            var rule = await ResolveRuleAsync(documentType, branchId, cancellationToken);
            var period = DocumentNumberFormatter.GetPeriod(rule.ResetType, documentDate);

            // เอกสารแยกตัวนับตามบริษัท/สาขาอยู่แล้ว ส่วนรหัส master data (ไม่มีบริษัท) แยกตัวนับตามรูปแบบ
            int? counterRuleId = companyId.HasValue ? null : rule.RuleId;

            // UPDLOCK + HOLDLOCK: ล็อกแถว (หรือช่วง key ถ้ายังไม่มีแถว) จนจบ transaction
            IQueryable<Domain.Entities.DOCUMENT_RUNNING> query;
            if (companyId.HasValue)
            {
                query = _context.DOCUMENT_RUNNING.FromSql($@"SELECT * FROM DOCUMENT_RUNNING WITH (UPDLOCK, HOLDLOCK, ROWLOCK)
                            WHERE COMPANY_ID = {companyId.Value} AND BRANCH_ID = {branchId!.Value}
                              AND DOCUMENT_TYPE = {documentType} AND PERIOD = {period}
                              AND DOCUMENT_RUNNING_SETTING_ID IS NULL");
            }
            else if (counterRuleId.HasValue)
            {
                query = _context.DOCUMENT_RUNNING.FromSql($@"SELECT * FROM DOCUMENT_RUNNING WITH (UPDLOCK, HOLDLOCK, ROWLOCK)
                            WHERE COMPANY_ID IS NULL AND BRANCH_ID IS NULL
                              AND DOCUMENT_TYPE = {documentType} AND PERIOD = {period}
                              AND DOCUMENT_RUNNING_SETTING_ID = {counterRuleId.Value}");
            }
            else
            {
                query = _context.DOCUMENT_RUNNING.FromSql($@"SELECT * FROM DOCUMENT_RUNNING WITH (UPDLOCK, HOLDLOCK, ROWLOCK)
                            WHERE COMPANY_ID IS NULL AND BRANCH_ID IS NULL
                              AND DOCUMENT_TYPE = {documentType} AND PERIOD = {period}
                              AND DOCUMENT_RUNNING_SETTING_ID IS NULL");
            }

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
                        .SetProperty(x => x.PREFIX, rule.Prefix)
                        .SetProperty(x => x.FORMAT, rule.Format)
                        .SetProperty(x => x.RUNNING_LENGTH, rule.RunningLength)
                        .SetProperty(x => x.LAST_UPDATE_ID, userId)
                        .SetProperty(x => x.LAST_UPDATE_DATE, now), cancellationToken);
            }
            else
            {
                runningNo = 1;

                var companyParam = new SqlParameter("@companyId", SqlDbType.Int) { Value = (object?)companyId ?? DBNull.Value };
                var branchParam = new SqlParameter("@branchId", SqlDbType.Int) { Value = companyId.HasValue ? branchId!.Value : DBNull.Value };
                var ruleParam = new SqlParameter("@ruleId", SqlDbType.Int) { Value = (object?)counterRuleId ?? DBNull.Value };

                // ใช้ SQL ตรง ๆ แทน Add + SaveChanges เพื่อไม่ flush entity อื่นที่ผู้เรียก track ไว้
                await _context.Database.ExecuteSqlAsync($@"
                    INSERT INTO DOCUMENT_RUNNING
                        (COMPANY_ID, BRANCH_ID, DOCUMENT_RUNNING_SETTING_ID, DOCUMENT_TYPE, PERIOD, RESET_TYPE, PREFIX, FORMAT, RUNNING_LENGTH,
                         LAST_RUNNING_NO, IS_ACTIVE, IS_DELETE, CREATED_BY_ID, CREATED_DATE, LAST_UPDATE_ID, LAST_UPDATE_DATE)
                    VALUES
                        ({companyParam}, {branchParam}, {ruleParam}, {documentType}, {period}, {rule.ResetType}, {rule.Prefix}, {rule.Format},
                         {rule.RunningLength}, {runningNo}, 1, 0, {userId}, {now}, {userId}, {now})", cancellationToken);
            }

            string? branchCode = null;
            if (branchId.HasValue && rule.Format.Contains("{BRANCH}", StringComparison.Ordinal))
            {
                branchCode = await _context.BRANCH
                    .AsNoTracking()
                    .Where(x => x.BRANCH_ID == branchId.Value)
                    .Select(x => x.BRANCH_CODE)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            return DocumentNumberFormatter.Format(rule.Format, rule.Prefix, documentDate, runningNo, rule.RunningLength, branchCode);
        }

        public static string GetPeriod(string resetType, DateTime documentDate)
            => DocumentNumberFormatter.GetPeriod(resetType, documentDate);

        public static string FormatNumber(string format, string? prefix, DateTime documentDate, int runningNo, int runningLength,
                                          string? branchCode = null)
            => DocumentNumberFormatter.Format(format, prefix, documentDate, runningNo, runningLength, branchCode);
    }
}
