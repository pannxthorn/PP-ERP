using Microsoft.EntityFrameworkCore;
using PP_ERP.Application.Common;
using PP_ERP.Application.Exceptions;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.Purchase;

namespace PP_ERP.Application.Organization.Purchase
{
    /// <summary>
    /// งานที่ใช้ร่วมกันในเอกสารฝั่งซื้อ PR / PO / GR: บริษัท/สาขาที่ทำงาน, เลขที่เอกสาร, สถานะ, ตรวจและบันทึกรายการสินค้า
    /// </summary>
    internal static class PurchaseCommon
    {
        private const int MaxNumberAttempts = 100;

        /// <summary>บริษัท/สาขาที่ผู้ใช้เลือกไว้บน topbar (เอกสารทุกใบผูกกับบริษัท/สาขา)</summary>
        public static (int CompanyId, int BranchId) RequireWorkContext(ICurrentUserService currentUser)
        {
            if (currentUser.COMPANY_ID is not int companyId || currentUser.BRANCH_ID is not int branchId)
                throw new ValidationException("กรุณาเลือกบริษัทและสาขาที่ทำงานก่อน");

            return (companyId, branchId);
        }

        /// <summary>
        /// เลขที่เอกสาร: ตั้งค่าอัตโนมัติไว้ = จองเลขถัดไป (ข้ามเลขที่ถูกพิมพ์เองไว้แล้ว), ไม่ได้ตั้ง = ใช้เลขที่ผู้ใช้พิมพ์
        /// เรียกภายใน ExecuteInTransactionAsync เพื่อให้เลขถูกจองพร้อมการบันทึก
        /// </summary>
        public static async Task<string> ResolveDocumentNoAsync(IDocumentNumberService documentNumber, string documentType,
                                                                int companyId, int branchId, DateTime documentDate, int userId,
                                                                string? manualNo, string documentName, Func<string, Task<bool>> isUsed)
        {
            if (await documentNumber.IsAutoAsync(documentType, branchId))
            {
                for (var i = 0; i < MaxNumberAttempts; i++)
                {
                    var no = await documentNumber.GenerateAsync(companyId, branchId, documentType, documentDate, userId);
                    if (!await isUsed(no)) return no;
                }

                throw new InvalidOperationException(
                    $"ออกเลขที่{documentName}อัตโนมัติไม่ได้ เพราะเลขที่สร้างซ้ำกับเอกสารเดิม {MaxNumberAttempts} ครั้ง กรุณาตรวจรูปแบบเลขรัน");
            }

            if (string.IsNullOrWhiteSpace(manualNo))
                throw new ValidationException($"กรุณาระบุเลขที่{documentName}");

            var trimmed = manualNo.Trim();
            if (trimmed.Length > 50)
                throw new ValidationException($"เลขที่{documentName}ยาวเกิน 50 ตัวอักษร");

            if (await isUsed(trimmed))
                throw new ConflictException($"เลขที่{documentName} '{trimmed}' มีอยู่แล้ว");

            return trimmed;
        }

        // ---------------------------------------------------------------- status

        public static string StatusName(string? code) => code switch
        {
            DocumentStatus.Draft => "ฉบับร่าง",
            DocumentStatus.Approved => "อนุมัติแล้ว",
            DocumentStatus.Closed => "ปิดแล้ว",
            DocumentStatus.Cancelled => "ยกเลิก",
            _ => code ?? "-"
        };

        /// <summary>เอกสารต้องอยู่ในสถานะที่กำหนด ไม่เช่นนั้นแจ้ง 400</summary>
        public static void EnsureStatus(IDOCUMENT_STATUS_ENTITY document, string action, params string[] allowed)
        {
            if (allowed.Contains(document.DOCUMENT_STATUS_CODE)) return;

            var allowedText = string.Join(" หรือ ", allowed.Select(StatusName));
            throw new ValidationException(
                $"{action}ไม่ได้ เพราะเอกสารอยู่ในสถานะ \"{StatusName(document.DOCUMENT_STATUS_CODE)}\" (ทำได้เฉพาะสถานะ{allowedText})");
        }

        /// <summary>ตั้งสถานะจาก FLEX DOCUMENT_STATUS (seed ไว้ใน migration)</summary>
        public static async Task SetStatusAsync(IUnitOfWork unitOfWork, IDOCUMENT_STATUS_ENTITY document, string code, int userId,
                                                string? reason = null)
        {
            var item = await unitOfWork.FlexItem.GetAsync(
                x => x.FLEX_ITEM_CODE == code && x.FLEX.FLEX_CODE == DocumentStatus.FlexCode && !x.IS_DELETE);
            if (item == null)
                throw new InvalidOperationException($"ไม่พบสถานะเอกสาร {code} ใน FLEX {DocumentStatus.FlexCode} กรุณารัน migration");

            var now = DateTime.Now;
            document.DOCUMENT_STATUS_ID = item.FLEX_ITEM_ID;
            document.DOCUMENT_STATUS_CODE = item.FLEX_ITEM_CODE;
            document.DOCUMENT_STATUS_NAME = item.FLEX_ITEM_NAME;
            if (reason != null)
                document.DOCUMENT_STATUS_REASON = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();

            if (code == DocumentStatus.Approved && document.APPROVED_BY_ID == null)
            {
                document.APPROVED_BY_ID = userId;
                document.APPROVED_DATE = now;
            }

            document.LAST_UPDATE_ID = userId;
            document.LAST_UPDATE_DATE = now;
        }

        // ---------------------------------------------------------------- lines

        /// <summary>ตรวจรายการสินค้าและโหลดสินค้าที่ใช้ (พร้อมหน่วยนับ)</summary>
        public static async Task<Dictionary<int, PRODUCT>> ValidateLinesAsync(IUnitOfWork unitOfWork, IReadOnlyList<PARAM_PURCHASE_LINE_DTO>? lines,
                                                                               bool allowDiscount)
        {
            if (lines == null || lines.Count == 0)
                throw new ValidationException("กรุณาเพิ่มรายการสินค้าอย่างน้อย 1 รายการ");

            for (var i = 0; i < lines.Count; i++)
            {
                var line = lines[i];
                var no = i + 1;
                if (line.PRODUCT_ID <= 0)
                    throw new ValidationException($"รายการที่ {no}: กรุณาเลือกสินค้า");
                if (line.QTY <= 0)
                    throw new ValidationException($"รายการที่ {no}: จำนวนต้องมากกว่า 0");
                if (line.UNIT_PRICE < 0)
                    throw new ValidationException($"รายการที่ {no}: ราคาต้องไม่ติดลบ");
                if (allowDiscount && line.DISCOUNT < 0)
                    throw new ValidationException($"รายการที่ {no}: ส่วนลดต้องไม่ติดลบ");
                if (allowDiscount && line.DISCOUNT > line.QTY * line.UNIT_PRICE)
                    throw new ValidationException($"รายการที่ {no}: ส่วนลดต้องไม่เกินมูลค่าสินค้า");
            }

            var ids = lines.Select(x => x.PRODUCT_ID).Distinct().ToList();
            var products = (await unitOfWork.Product.GetManyAsync(
                    x => ids.Contains(x.PRODUCT_ID) && !x.IS_DELETE, q => q.Include(p => p.UOM)))
                .ToDictionary(x => x.PRODUCT_ID);

            var missing = ids.FirstOrDefault(id => !products.ContainsKey(id));
            if (missing != 0)
                throw new ValidationException($"ไม่พบสินค้าที่เลือก (รหัสสินค้า ID {missing})");

            return products;
        }

        /// <summary>
        /// บันทึกรายการตามที่ส่งมา: LINE_ID เดิม = แก้ไข, 0 = เพิ่มใหม่, รายการเดิมที่ไม่ได้ส่งมา = soft delete
        /// ชื่อ/รหัสสินค้าและหน่วยนับถูกเก็บสำเนาไว้ ณ วันที่บันทึก
        /// </summary>
        public static void MergeLines<TLine>(ICollection<TLine> current, IReadOnlyList<PARAM_PURCHASE_LINE_DTO> lines, Func<TLine, int> idOf,
                                             IReadOnlyDictionary<int, PRODUCT> products, bool allowDiscount, int userId,
                                             Action<TLine, PARAM_PURCHASE_LINE_DTO> applyExtra)
            where TLine : class, IPURCHASE_LINE_ENTITY, new()
        {
            var now = DateTime.Now;
            var active = current.Where(l => !l.IS_DELETE).ToList();
            var keepIds = lines.Where(l => l.LINE_ID > 0).Select(l => l.LINE_ID).ToHashSet();

            foreach (var removed in active.Where(l => !keepIds.Contains(idOf(l))))
            {
                removed.IS_DELETE = true;
                removed.IS_ACTIVE = false;
                removed.LAST_UPDATE_ID = userId;
                removed.LAST_UPDATE_DATE = now;
            }

            var lineNo = 1;
            foreach (var data in lines)
            {
                TLine? line = null;
                if (data.LINE_ID > 0)
                {
                    line = active.FirstOrDefault(l => idOf(l) == data.LINE_ID)
                           ?? throw new ValidationException($"รายการที่ {lineNo}: ไม่พบรายการเดิม กรุณาโหลดเอกสารใหม่");
                }
                else
                {
                    line = new TLine
                    {
                        IS_ACTIVE = true,
                        IS_DELETE = false,
                        CREATED_BY_ID = userId,
                        CREATED_DATE = now,
                        ROW_UN = Guid.NewGuid()
                    };
                    current.Add(line);
                }

                var product = products[data.PRODUCT_ID];
                var discount = allowDiscount ? data.DISCOUNT : 0m;

                line.LINE_NO = lineNo++;
                line.PRODUCT_ID = product.PRODUCT_ID;
                line.PRODUCT_CODE = product.PRODUCT_CODE;
                line.PRODUCT_NAME = product.PRODUCT_NAME;
                line.UOM_ID = product.UOM_ID;
                line.UOM_NAME = product.UOM?.UOM_NAME;
                line.QTY = data.QTY;
                line.UNIT_PRICE = data.UNIT_PRICE;
                line.AMOUNT = PurchaseTotals.LineAmount(data.QTY, data.UNIT_PRICE, discount);
                line.REMARK = string.IsNullOrWhiteSpace(data.REMARK) ? null : data.REMARK.Trim();
                line.LAST_UPDATE_ID = userId;
                line.LAST_UPDATE_DATE = now;

                applyExtra(line, data);
            }
        }

        /// <summary>
        /// ตรวจจำนวนที่ดึงจากเอกสารต้นทาง: รวมทุกรายการของเอกสารนี้ที่อ้างรายการต้นทางเดียวกัน
        /// ต้องไม่เกิน (จำนวนต้นทาง - จำนวนที่เอกสารอื่นดึงไปแล้ว)
        /// </summary>
        public static void EnsureWithinRemaining(IReadOnlyList<PARAM_PURCHASE_LINE_DTO> lines,
                                                 IReadOnlyDictionary<int, (int ProductId, decimal Qty, string? ProductName)> sourceLines,
                                                 IReadOnlyDictionary<int, decimal> usedByOthers, string sourceName)
        {
            for (var i = 0; i < lines.Count; i++)
            {
                var refId = lines[i].REF_LINE_ID;
                if (refId == null) continue;

                if (!sourceLines.TryGetValue(refId.Value, out var source))
                    throw new ValidationException($"รายการที่ {i + 1}: ไม่พบรายการใน{sourceName}ที่อ้างอิง");

                if (source.ProductId != lines[i].PRODUCT_ID)
                    throw new ValidationException($"รายการที่ {i + 1}: สินค้าต้องตรงกับรายการใน{sourceName}");
            }

            foreach (var group in lines.Where(l => l.REF_LINE_ID != null).GroupBy(l => l.REF_LINE_ID!.Value))
            {
                var source = sourceLines[group.Key];
                var remaining = source.Qty - usedByOthers.GetValueOrDefault(group.Key);
                var requested = group.Sum(l => l.QTY);
                if (requested > remaining)
                    throw new ValidationException(
                        $"{source.ProductName}: จำนวน {requested:N2} เกินจำนวนคงเหลือใน{sourceName} ({Math.Max(remaining, 0):N2})");
            }
        }

        // ---------------------------------------------------------------- vat

        public static (string VatType, decimal VatRate) NormalizeVat(string? vatType, decimal vatRate)
        {
            var type = string.IsNullOrWhiteSpace(vatType) ? PurchaseVatTypes.Exclude : vatType.Trim().ToUpperInvariant();
            if (!PurchaseVatTypes.IsValid(type))
                throw new ValidationException("ประเภท VAT ไม่ถูกต้อง");

            if (type == PurchaseVatTypes.None) return (type, 0m);

            if (vatRate < 0 || vatRate > 100)
                throw new ValidationException("อัตรา VAT ต้องอยู่ระหว่าง 0 ถึง 100");

            return (type, vatRate);
        }

        public static PURCHASE_TOTALS_DTO CalculateTotals(IEnumerable<IPURCHASE_LINE_ENTITY> activeLines, decimal headerDiscount, string vatType, decimal vatRate)
        {
            var lineAmounts = activeLines.Select(l => l.AMOUNT).ToList();
            if (headerDiscount < 0)
                throw new ValidationException("ส่วนลดท้ายบิลต้องไม่ติดลบ");
            if (headerDiscount > lineAmounts.Sum())
                throw new ValidationException("ส่วนลดท้ายบิลต้องไม่เกินยอดรวมสินค้า");

            return PurchaseTotals.Calculate(lineAmounts, headerDiscount, vatType, vatRate);
        }

        public static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
