using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PP_ERP.Application.Common;
using PP_ERP.Application.Exceptions;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.Purchase;
using PP_ERP.DTO.PurchaseOrder;

namespace PP_ERP.Application.Organization.PurchaseOrder
{
    /// <summary>งานที่ใช้ร่วมกันระหว่าง handler ของใบสั่งซื้อ (PO)</summary>
    internal static class PurchaseOrderHelper
    {
        public const string DocumentName = "ใบสั่งซื้อ";

        public static readonly Expression<Func<PURCHASE_ORDER, RESULT_PURCHASE_ORDER_DTO>> Projection = x => new RESULT_PURCHASE_ORDER_DTO
        {
            PURCHASE_ORDER_ID = x.PURCHASE_ORDER_ID,
            PURCHASE_ORDER_NO = x.PURCHASE_ORDER_NO,
            PURCHASE_ORDER_DATE = x.PURCHASE_ORDER_DATE,
            DELIVERY_DATE = x.DELIVERY_DATE,
            VENDOR_ID = x.VENDOR_ID,
            VENDOR_CODE = x.VENDOR_CODE,
            VENDOR_FULLNAME = x.VENDOR_FULLNAME,
            PURCHASE_REQUEST_ID = x.PURCHASE_REQUEST_ID,
            PURCHASE_REQUEST_NO = x.PURCHASE_REQUEST_NO,
            PAYMENT_TERM_ID = x.PAYMENT_TERM_ID,
            PAYMENT_TERM_NAME = x.PAYMENT_TERM != null ? x.PAYMENT_TERM.PAYMENT_TERM_NAME : null,
            CREDIT_DAYS = x.CREDIT_DAYS,
            REFERENCE_NO = x.REFERENCE_NO,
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

        public static readonly Expression<Func<PURCHASE_ORDER_LINE, RESULT_PURCHASE_LINE_DTO>> LineProjection = x => new RESULT_PURCHASE_LINE_DTO
        {
            LINE_ID = x.PURCHASE_ORDER_LINE_ID,
            LINE_NO = x.LINE_NO,
            REF_LINE_ID = x.PURCHASE_REQUEST_LINE_ID,
            PRODUCT_ID = x.PRODUCT_ID,
            PRODUCT_CODE = x.PRODUCT_CODE,
            PRODUCT_NAME = x.PRODUCT_NAME,
            UOM_ID = x.UOM_ID,
            UOM_NAME = x.UOM_NAME,
            QTY = x.QTY,
            UNIT_PRICE = x.UNIT_PRICE,
            DISCOUNT = x.DISCOUNT,
            AMOUNT = x.AMOUNT,
            PROCESSED_QTY = x.RECEIVED_QTY,
            REMARK = x.REMARK
        };

        public static async Task<RESULT_PURCHASE_ORDER_DTO?> GetResultAsync(IUnitOfWork unitOfWork, int id, int companyId, int branchId)
        {
            var header = (await unitOfWork.PurchaseOrder.GetManyAsync(
                x => x.PURCHASE_ORDER_ID == id && x.COMPANY_ID == companyId && x.BRANCH_ID == branchId && !x.IS_DELETE,
                Projection)).FirstOrDefault();
            if (header == null) return null;

            header.LINES = (await unitOfWork.PurchaseOrderLine.GetManyAsync(
                    x => x.PURCHASE_ORDER_ID == id && !x.IS_DELETE, LineProjection))
                .OrderBy(x => x.LINE_NO)
                .ToList();
            return header;
        }

        public static Task<PURCHASE_ORDER> LoadAsync(IUnitOfWork unitOfWork, int id, int companyId, int branchId)
            => unitOfWork.PurchaseOrder.GetAsync(
                x => x.PURCHASE_ORDER_ID == id && x.COMPANY_ID == companyId && x.BRANCH_ID == branchId && !x.IS_DELETE,
                q => q.Include(x => x.LINES), asNoTracking: false);

        /// <summary>
        /// ตรวจข้อมูลแล้วคัดลอกลง entity (หัวเอกสาร รายการ ยอดเงิน)
        /// ถ้าอ้างอิงใบขอซื้อ: ใบขอซื้อต้องอนุมัติแล้ว สินค้าต้องตรง และจำนวนต้องไม่เกินที่เหลือ
        /// </summary>
        public static async Task ValidateAndApplyAsync(IUnitOfWork unitOfWork, PURCHASE_ORDER entity, PARAM_PURCHASE_ORDER_DTO data,
                                                       int companyId, int branchId, int userId)
        {
            if (data.PURCHASE_ORDER_DATE == default)
                throw new ValidationException("กรุณาระบุวันที่ใบสั่งซื้อ");
            if (data.DELIVERY_DATE != null && data.DELIVERY_DATE.Value.Date < data.PURCHASE_ORDER_DATE.Date)
                throw new ValidationException("วันที่ส่งของต้องไม่ก่อนวันที่ใบสั่งซื้อ");
            if (data.CREDIT_DAYS < 0)
                throw new ValidationException("จำนวนวันเครดิตต้องไม่ติดลบ");

            var vendor = data.VENDOR_ID > 0
                ? await unitOfWork.Vendor.GetAsync(x => x.VENDOR_ID == data.VENDOR_ID && !x.IS_DELETE)
                : null;
            if (vendor == null)
                throw new ValidationException("กรุณาเลือกผู้ขาย");
            if (!vendor.IS_ACTIVE && vendor.VENDOR_ID != entity.VENDOR_ID)
                throw new ValidationException("ผู้ขายที่เลือกถูกปิดใช้งานอยู่");

            if (data.PAYMENT_TERM_ID != null
                && !await unitOfWork.PaymentTerm.AnyAsync(x => x.PAYMENT_TERM_ID == data.PAYMENT_TERM_ID && !x.IS_DELETE))
                throw new ValidationException("ไม่พบเงื่อนไขการชำระเงินที่เลือก");

            var (vatType, vatRate) = PurchaseCommon.NormalizeVat(data.VAT_TYPE, data.VAT_RATE);
            var products = await PurchaseCommon.ValidateLinesAsync(unitOfWork, data.LINES, allowDiscount: true);

            PURCHASE_REQUEST? request = null;
            if (data.PURCHASE_REQUEST_ID is int requestId)
            {
                request = await unitOfWork.PurchaseRequest.GetAsync(
                    x => x.PURCHASE_REQUEST_ID == requestId && x.COMPANY_ID == companyId && x.BRANCH_ID == branchId && !x.IS_DELETE,
                    q => q.Include(x => x.LINES));
                if (request == null)
                    throw new ValidationException("ไม่พบใบขอซื้อที่อ้างอิง");

                var linkedBefore = entity.PURCHASE_REQUEST_ID == requestId;
                var allowed = linkedBefore
                    ? request.DOCUMENT_STATUS_CODE is DocumentStatus.Approved or DocumentStatus.Closed
                    : request.DOCUMENT_STATUS_CODE == DocumentStatus.Approved;
                if (!allowed)
                    throw new ValidationException(
                        $"ดึงใบขอซื้อ {request.PURCHASE_REQUEST_NO} ไม่ได้ เพราะอยู่ในสถานะ \"{PurchaseCommon.StatusName(request.DOCUMENT_STATUS_CODE)}\" (ต้องอนุมัติแล้ว)");

                var sourceLines = request.LINES.Where(l => !l.IS_DELETE)
                    .ToDictionary(l => l.PURCHASE_REQUEST_LINE_ID, l => (l.PRODUCT_ID, l.QTY, l.PRODUCT_NAME));
                var sourceIds = sourceLines.Keys.ToList();
                var thisId = entity.PURCHASE_ORDER_ID;
                var usedByOthers = (await unitOfWork.PurchaseOrderLine.GetManyAsync(
                        x => x.PURCHASE_REQUEST_LINE_ID != null && sourceIds.Contains(x.PURCHASE_REQUEST_LINE_ID.Value)
                             && x.PURCHASE_ORDER_ID != thisId && !x.IS_DELETE && !x.PURCHASE_ORDER.IS_DELETE
                             && x.PURCHASE_ORDER.DOCUMENT_STATUS_CODE != DocumentStatus.Cancelled,
                        x => new { LineId = x.PURCHASE_REQUEST_LINE_ID!.Value, x.QTY }))
                    .GroupBy(x => x.LineId)
                    .ToDictionary(g => g.Key, g => g.Sum(x => x.QTY));

                PurchaseCommon.EnsureWithinRemaining(data.LINES, sourceLines, usedByOthers, "ใบขอซื้อ");
            }

            entity.PURCHASE_ORDER_DATE = data.PURCHASE_ORDER_DATE.Date;
            entity.DELIVERY_DATE = data.DELIVERY_DATE?.Date;
            entity.VENDOR_ID = vendor.VENDOR_ID;
            entity.VENDOR_CODE = vendor.VENDOR_CODE;
            entity.VENDOR_FULLNAME = vendor.VENDOR_FULLNAME ?? vendor.VENDOR_NAME;
            entity.PURCHASE_REQUEST_ID = request?.PURCHASE_REQUEST_ID;
            entity.PURCHASE_REQUEST_NO = request?.PURCHASE_REQUEST_NO;
            entity.PAYMENT_TERM_ID = data.PAYMENT_TERM_ID;
            entity.CREDIT_DAYS = data.CREDIT_DAYS;
            entity.REFERENCE_NO = PurchaseCommon.Clean(data.REFERENCE_NO);
            entity.REMARK = PurchaseCommon.Clean(data.REMARK);
            entity.VAT_TYPE = vatType;

            PurchaseCommon.MergeLines(entity.LINES, data.LINES, l => l.PURCHASE_ORDER_LINE_ID, products, allowDiscount: true, userId,
                (line, p) =>
                {
                    line.DISCOUNT = p.DISCOUNT;
                    line.PURCHASE_REQUEST_LINE_ID = request != null ? p.REF_LINE_ID : null;
                });

            var totals = PurchaseCommon.CalculateTotals(entity.LINES.Where(l => !l.IS_DELETE), data.DISCOUNT, vatType, vatRate);
            ApplyTotals(entity, totals);

            entity.LAST_UPDATE_ID = userId;
            entity.LAST_UPDATE_DATE = DateTime.Now;
        }

        private static void ApplyTotals(PURCHASE_ORDER entity, PURCHASE_TOTALS_DTO totals)
        {
            // ยังไม่รองรับสกุลเงินต่างประเทศ: ช่อง _FC เท่ากับเงินบาท
            entity.VAT_RATE = totals.VAT_RATE;
            entity.SUB_TOTAL = entity.SUB_TOTAL_FC = totals.SUB_TOTAL;
            entity.DISCOUNT = entity.DISCOUNT_FC = totals.DISCOUNT;
            entity.PRICE_AFTER_DISCOUNT = entity.PRICE_AFTER_DISCOUNT_FC = totals.PRICE_AFTER_DISCOUNT;
            entity.PRICE_BEFORE_VAT = entity.PRICE_BEFORE_VAT_FC = entity.PRICE_BEFORE_VAT_BASE = totals.PRICE_BEFORE_VAT;
            entity.VAT = totals.VAT;
            entity.PRICE_AFTER_VAT = entity.PRICE_AFTER_VAT_FC = totals.PRICE_AFTER_VAT;
            entity.GRAND_TOTAL = entity.GRAND_TOTAL_FC = totals.GRAND_TOTAL;
        }

        /// <summary>ใบสั่งซื้อที่มีใบรับสินค้า (ที่ยังไม่ยกเลิก) อ้างอิงอยู่ ยกเลิกไม่ได้</summary>
        public static async Task EnsureNotReferencedAsync(IUnitOfWork unitOfWork, int id, string action)
        {
            var receipts = (await unitOfWork.GoodsReceipt.GetManyAsync(
                x => x.PURCHASE_ORDER_ID == id && !x.IS_DELETE && x.DOCUMENT_STATUS_CODE != DocumentStatus.Cancelled,
                x => x.GOODS_RECEIPT_NO)).ToList();

            if (receipts.Count > 0)
                throw new ConflictException($"{action}ไม่ได้ เพราะมีใบรับสินค้าอ้างอิงอยู่: {string.Join(", ", receipts.Take(5))}");
        }
    }
}
