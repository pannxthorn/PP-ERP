using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PP_ERP.Application.Common;
using PP_ERP.Application.Exceptions;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.GoodsReceipt;
using PP_ERP.DTO.Purchase;

namespace PP_ERP.Application.Organization.GoodsReceipt
{
    /// <summary>งานที่ใช้ร่วมกันระหว่าง handler ของใบรับสินค้า (GR)</summary>
    internal static class GoodsReceiptHelper
    {
        public const string DocumentName = "ใบรับสินค้า";

        public static readonly Expression<Func<GOODS_RECEIPT, RESULT_GOODS_RECEIPT_DTO>> Projection = x => new RESULT_GOODS_RECEIPT_DTO
        {
            GOODS_RECEIPT_ID = x.GOODS_RECEIPT_ID,
            GOODS_RECEIPT_NO = x.GOODS_RECEIPT_NO,
            GOODS_RECEIPT_DATE = x.GOODS_RECEIPT_DATE,
            VENDOR_ID = x.VENDOR_ID,
            VENDOR_CODE = x.VENDOR_CODE,
            VENDOR_FULLNAME = x.VENDOR_FULLNAME,
            PURCHASE_ORDER_ID = x.PURCHASE_ORDER_ID,
            PURCHASE_ORDER_NO = x.PURCHASE_ORDER_NO,
            VENDOR_INVOICE_NO = x.VENDOR_INVOICE_NO,
            VENDOR_INVOICE_DATE = x.VENDOR_INVOICE_DATE,
            VAT_TYPE = x.VAT_TYPE,
            VAT_RATE = x.VAT_RATE,
            SUB_TOTAL = x.SUB_TOTAL,
            DISCOUNT = x.DISCOUNT,
            PRICE_AFTER_DISCOUNT = x.PRICE_AFTER_DISCOUNT,
            PRICE_BEFORE_VAT = x.PRICE_BEFORE_VAT,
            VAT = x.VAT,
            PRICE_AFTER_VAT = x.PRICE_AFTER_VAT,
            GRAND_TOTAL = x.GRAND_TOTAL,
            COMPANY_ID = x.COMPANY_ID,
            BRANCH_ID = x.BRANCH_ID,
            BRANCH_NAME = x.BRANCH.BRANCH_NAME,
            REMARK = x.REMARK,
            DOCUMENT_STATUS_ID = x.DOCUMENT_STATUS_ID,
            DOCUMENT_STATUS_CODE = x.DOCUMENT_STATUS_CODE,
            DOCUMENT_STATUS_NAME = x.DOCUMENT_STATUS_NAME,
            DOCUMENT_STATUS_REASON = x.DOCUMENT_STATUS_REASON,
            APPROVED_BY_ID = x.APPROVED_BY_ID,
            APPROVED_DATE = x.APPROVED_DATE,
            IS_ACTIVE = x.IS_ACTIVE,
            IS_DELETE = x.IS_DELETE,
            CREATED_BY_ID = x.CREATED_BY_ID,
            CREATED_DATE = x.CREATED_DATE,
            LAST_UPDATE_ID = x.LAST_UPDATE_ID,
            LAST_UPDATE_DATE = x.LAST_UPDATE_DATE,
            ROW_UN = x.ROW_UN
        };

        public static readonly Expression<Func<GOODS_RECEIPT_LINE, RESULT_PURCHASE_LINE_DTO>> LineProjection = x => new RESULT_PURCHASE_LINE_DTO
        {
            LINE_ID = x.GOODS_RECEIPT_LINE_ID,
            LINE_NO = x.LINE_NO,
            REF_LINE_ID = x.PURCHASE_ORDER_LINE_ID,
            PRODUCT_ID = x.PRODUCT_ID,
            PRODUCT_CODE = x.PRODUCT_CODE,
            PRODUCT_NAME = x.PRODUCT_NAME,
            UOM_ID = x.UOM_ID,
            UOM_NAME = x.UOM_NAME,
            QTY = x.QTY,
            UNIT_PRICE = x.UNIT_PRICE,
            DISCOUNT = x.DISCOUNT,
            AMOUNT = x.AMOUNT,
            PROCESSED_QTY = 0,
            REMARK = x.REMARK
        };

        public static async Task<RESULT_GOODS_RECEIPT_DTO?> GetResultAsync(IUnitOfWork unitOfWork, int id, int companyId, int branchId)
        {
            var header = (await unitOfWork.GoodsReceipt.GetManyAsync(
                x => x.GOODS_RECEIPT_ID == id && x.COMPANY_ID == companyId && x.BRANCH_ID == branchId && !x.IS_DELETE,
                Projection)).FirstOrDefault();
            if (header == null) return null;

            header.LINES = (await unitOfWork.GoodsReceiptLine.GetManyAsync(
                    x => x.GOODS_RECEIPT_ID == id && !x.IS_DELETE, LineProjection))
                .OrderBy(x => x.LINE_NO)
                .ToList();
            return header;
        }

        public static Task<GOODS_RECEIPT> LoadAsync(IUnitOfWork unitOfWork, int id, int companyId, int branchId)
            => unitOfWork.GoodsReceipt.GetAsync(
                x => x.GOODS_RECEIPT_ID == id && x.COMPANY_ID == companyId && x.BRANCH_ID == branchId && !x.IS_DELETE,
                q => q.Include(x => x.LINES), asNoTracking: false);

        /// <summary>
        /// ตรวจข้อมูลแล้วคัดลอกลง entity
        /// ถ้าอ้างอิงใบสั่งซื้อ: ใบสั่งซื้อต้องอนุมัติแล้ว ผู้ขายและสินค้าต้องตรง และรับได้ไม่เกินจำนวนที่ยังค้างรับ
        /// </summary>
        public static async Task ValidateAndApplyAsync(IUnitOfWork unitOfWork, GOODS_RECEIPT entity, PARAM_GOODS_RECEIPT_DTO data,
                                                       int companyId, int branchId, int userId)
        {
            if (data.GOODS_RECEIPT_DATE == default)
                throw new ValidationException("กรุณาระบุวันที่รับสินค้า");

            PURCHASE_ORDER? order = null;
            if (data.PURCHASE_ORDER_ID is int orderId)
            {
                order = await unitOfWork.PurchaseOrder.GetAsync(
                    x => x.PURCHASE_ORDER_ID == orderId && x.COMPANY_ID == companyId && x.BRANCH_ID == branchId && !x.IS_DELETE,
                    q => q.Include(x => x.LINES));
                if (order == null)
                    throw new ValidationException("ไม่พบใบสั่งซื้อที่อ้างอิง");

                var linkedBefore = entity.PURCHASE_ORDER_ID == orderId;
                var allowed = linkedBefore
                    ? order.DOCUMENT_STATUS_CODE is DocumentStatus.Approved or DocumentStatus.Closed
                    : order.DOCUMENT_STATUS_CODE == DocumentStatus.Approved;
                if (!allowed)
                    throw new ValidationException(
                        $"ดึงใบสั่งซื้อ {order.PURCHASE_ORDER_NO} ไม่ได้ เพราะอยู่ในสถานะ \"{PurchaseCommon.StatusName(order.DOCUMENT_STATUS_CODE)}\" (ต้องอนุมัติแล้ว)");

                // รับสินค้าตามใบสั่งซื้อ: ผู้ขายต้องเป็นรายเดียวกัน
                if (data.VENDOR_ID > 0 && data.VENDOR_ID != order.VENDOR_ID)
                    throw new ValidationException($"ผู้ขายต้องตรงกับใบสั่งซื้อ {order.PURCHASE_ORDER_NO}");
                data.VENDOR_ID = order.VENDOR_ID;
            }

            var vendor = data.VENDOR_ID > 0
                ? await unitOfWork.Vendor.GetAsync(x => x.VENDOR_ID == data.VENDOR_ID && !x.IS_DELETE)
                : null;
            if (vendor == null)
                throw new ValidationException("กรุณาเลือกผู้ขาย");
            if (!vendor.IS_ACTIVE && order == null && vendor.VENDOR_ID != entity.VENDOR_ID)
                throw new ValidationException("ผู้ขายที่เลือกถูกปิดใช้งานอยู่");

            var (vatType, vatRate) = PurchaseCommon.NormalizeVat(data.VAT_TYPE, data.VAT_RATE);
            var products = await PurchaseCommon.ValidateLinesAsync(unitOfWork, data.LINES, allowDiscount: true);

            if (order != null)
            {
                var sourceLines = order.LINES.Where(l => !l.IS_DELETE)
                    .ToDictionary(l => l.PURCHASE_ORDER_LINE_ID, l => (l.PRODUCT_ID, l.QTY, l.PRODUCT_NAME));
                var sourceIds = sourceLines.Keys.ToList();
                var thisId = entity.GOODS_RECEIPT_ID;
                var usedByOthers = (await unitOfWork.GoodsReceiptLine.GetManyAsync(
                        x => x.PURCHASE_ORDER_LINE_ID != null && sourceIds.Contains(x.PURCHASE_ORDER_LINE_ID.Value)
                             && x.GOODS_RECEIPT_ID != thisId && !x.IS_DELETE && !x.GOODS_RECEIPT.IS_DELETE
                             && x.GOODS_RECEIPT.DOCUMENT_STATUS_CODE != DocumentStatus.Cancelled,
                        x => new { LineId = x.PURCHASE_ORDER_LINE_ID!.Value, x.QTY }))
                    .GroupBy(x => x.LineId)
                    .ToDictionary(g => g.Key, g => g.Sum(x => x.QTY));

                PurchaseCommon.EnsureWithinRemaining(data.LINES, sourceLines, usedByOthers, "ใบสั่งซื้อ");
            }

            entity.GOODS_RECEIPT_DATE = data.GOODS_RECEIPT_DATE.Date;
            entity.VENDOR_ID = vendor.VENDOR_ID;
            entity.VENDOR_CODE = vendor.VENDOR_CODE;
            entity.VENDOR_FULLNAME = vendor.VENDOR_FULLNAME ?? vendor.VENDOR_NAME;
            entity.PURCHASE_ORDER_ID = order?.PURCHASE_ORDER_ID;
            entity.PURCHASE_ORDER_NO = order?.PURCHASE_ORDER_NO;
            entity.VENDOR_INVOICE_NO = PurchaseCommon.Clean(data.VENDOR_INVOICE_NO);
            entity.VENDOR_INVOICE_DATE = data.VENDOR_INVOICE_DATE?.Date;
            entity.REMARK = PurchaseCommon.Clean(data.REMARK);
            entity.VAT_TYPE = vatType;

            PurchaseCommon.MergeLines(entity.LINES, data.LINES, l => l.GOODS_RECEIPT_LINE_ID, products, allowDiscount: true, userId,
                (line, p) =>
                {
                    line.DISCOUNT = p.DISCOUNT;
                    line.PURCHASE_ORDER_LINE_ID = order != null ? p.REF_LINE_ID : null;
                });

            var totals = PurchaseCommon.CalculateTotals(entity.LINES.Where(l => !l.IS_DELETE), data.DISCOUNT, vatType, vatRate);
            entity.VAT_RATE = totals.VAT_RATE;
            entity.SUB_TOTAL = totals.SUB_TOTAL;
            entity.DISCOUNT = totals.DISCOUNT;
            entity.PRICE_AFTER_DISCOUNT = totals.PRICE_AFTER_DISCOUNT;
            entity.PRICE_BEFORE_VAT = totals.PRICE_BEFORE_VAT;
            entity.VAT = totals.VAT;
            entity.PRICE_AFTER_VAT = totals.PRICE_AFTER_VAT;
            entity.GRAND_TOTAL = totals.GRAND_TOTAL;

            entity.LAST_UPDATE_ID = userId;
            entity.LAST_UPDATE_DATE = DateTime.Now;
        }

        /// <summary>
        /// รายการรับเข้าสต็อกของใบรับสินค้า: ต้นทุน = มูลค่ารายการ x (ยอดก่อน VAT / ยอดรวมสินค้า)
        /// คือกระจายส่วนลดท้ายบิลตามสัดส่วน และไม่รวม VAT (ทั้งแบบแยกและรวม VAT)
        /// </summary>
        public static StockPosting BuildStockPosting(GOODS_RECEIPT entity, int userId)
        {
            var factor = entity.SUB_TOTAL == 0 ? 0m : entity.PRICE_BEFORE_VAT / entity.SUB_TOTAL;
            return new StockPosting
            {
                DocumentType = DocumentTypes.GoodsReceipt,
                DocumentId = entity.GOODS_RECEIPT_ID,
                DocumentNo = entity.GOODS_RECEIPT_NO,
                CompanyId = entity.COMPANY_ID,
                BranchId = entity.BRANCH_ID,
                DocumentDate = entity.GOODS_RECEIPT_DATE,
                UserId = userId,
                Lines = entity.LINES
                    .Where(l => !l.IS_DELETE && l.QTY > 0)
                    .OrderBy(l => l.LINE_NO)
                    .Select(l => new StockPostingLine
                    {
                        DocumentLineId = l.GOODS_RECEIPT_LINE_ID,
                        ProductId = l.PRODUCT_ID,
                        QtyIn = l.QTY,
                        CostAmount = l.AMOUNT * factor,
                        Remark = entity.VENDOR_FULLNAME
                    })
                    .ToList()
            };
        }
    }
}
