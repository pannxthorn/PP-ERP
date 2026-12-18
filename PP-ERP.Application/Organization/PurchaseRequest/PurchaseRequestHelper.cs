using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PP_ERP.Application.Exceptions;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.Purchase;
using PP_ERP.DTO.PurchaseRequest;

namespace PP_ERP.Application.Organization.PurchaseRequest
{
    /// <summary>งานที่ใช้ร่วมกันระหว่าง handler ของใบขอซื้อ (PR)</summary>
    internal static class PurchaseRequestHelper
    {
        public const string DocumentName = "ใบขอซื้อ";

        public static readonly Expression<Func<PURCHASE_REQUEST, RESULT_PURCHASE_REQUEST_DTO>> Projection = x => new RESULT_PURCHASE_REQUEST_DTO
        {
            PURCHASE_REQUEST_ID = x.PURCHASE_REQUEST_ID,
            PURCHASE_REQUEST_NO = x.PURCHASE_REQUEST_NO,
            PURCHASE_REQUEST_DATE = x.PURCHASE_REQUEST_DATE,
            REQUIRED_DATE = x.REQUIRED_DATE,
            REQUESTER_NAME = x.REQUESTER_NAME,
            DEPARTMENT = x.DEPARTMENT,
            TOTAL_AMOUNT = x.TOTAL_AMOUNT,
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

        public static readonly Expression<Func<PURCHASE_REQUEST_LINE, RESULT_PURCHASE_LINE_DTO>> LineProjection = x => new RESULT_PURCHASE_LINE_DTO
        {
            LINE_ID = x.PURCHASE_REQUEST_LINE_ID,
            LINE_NO = x.LINE_NO,
            PRODUCT_ID = x.PRODUCT_ID,
            PRODUCT_CODE = x.PRODUCT_CODE,
            PRODUCT_NAME = x.PRODUCT_NAME,
            UOM_ID = x.UOM_ID,
            UOM_NAME = x.UOM_NAME,
            QTY = x.QTY,
            UNIT_PRICE = x.UNIT_PRICE,
            AMOUNT = x.AMOUNT,
            PROCESSED_QTY = x.ORDERED_QTY,
            REMARK = x.REMARK
        };

        public static async Task<RESULT_PURCHASE_REQUEST_DTO?> GetResultAsync(IUnitOfWork unitOfWork, int id, int companyId, int branchId)
        {
            var header = (await unitOfWork.PurchaseRequest.GetManyAsync(
                x => x.PURCHASE_REQUEST_ID == id && x.COMPANY_ID == companyId && x.BRANCH_ID == branchId && !x.IS_DELETE,
                Projection)).FirstOrDefault();
            if (header == null) return null;

            header.LINES = (await unitOfWork.PurchaseRequestLine.GetManyAsync(
                    x => x.PURCHASE_REQUEST_ID == id && !x.IS_DELETE, LineProjection))
                .OrderBy(x => x.LINE_NO)
                .ToList();
            return header;
        }

        /// <summary>โหลดเอกสาร (tracked) พร้อมรายการ สำหรับแก้ไข/เปลี่ยนสถานะ</summary>
        public static Task<PURCHASE_REQUEST> LoadAsync(IUnitOfWork unitOfWork, int id, int companyId, int branchId)
            => unitOfWork.PurchaseRequest.GetAsync(
                x => x.PURCHASE_REQUEST_ID == id && x.COMPANY_ID == companyId && x.BRANCH_ID == branchId && !x.IS_DELETE,
                q => q.Include(x => x.LINES), asNoTracking: false);

        public static void ValidateHeader(PARAM_PURCHASE_REQUEST_DTO data)
        {
            if (data.PURCHASE_REQUEST_DATE == default)
                throw new ValidationException("กรุณาระบุวันที่ใบขอซื้อ");

            if (data.REQUIRED_DATE != null && data.REQUIRED_DATE.Value.Date < data.PURCHASE_REQUEST_DATE.Date)
                throw new ValidationException("วันที่ต้องการต้องไม่ก่อนวันที่ใบขอซื้อ");
        }

        public static void Apply(PURCHASE_REQUEST entity, PARAM_PURCHASE_REQUEST_DTO data, IReadOnlyDictionary<int, PRODUCT> products, int userId)
        {
            entity.PURCHASE_REQUEST_DATE = data.PURCHASE_REQUEST_DATE.Date;
            entity.REQUIRED_DATE = data.REQUIRED_DATE?.Date;
            entity.REQUESTER_NAME = PurchaseCommon.Clean(data.REQUESTER_NAME);
            entity.DEPARTMENT = PurchaseCommon.Clean(data.DEPARTMENT);
            entity.REMARK = PurchaseCommon.Clean(data.REMARK);

            // ใบขอซื้อไม่มีเอกสารต้นทางและไม่มีส่วนลด
            PurchaseCommon.MergeLines(entity.LINES, data.LINES, l => l.PURCHASE_REQUEST_LINE_ID, products, allowDiscount: false, userId,
                (_, _) => { });

            entity.TOTAL_AMOUNT = entity.LINES.Where(l => !l.IS_DELETE).Sum(l => l.AMOUNT);
            entity.LAST_UPDATE_ID = userId;
            entity.LAST_UPDATE_DATE = DateTime.Now;
        }

        /// <summary>ใบขอซื้อที่ถูกดึงไปเปิด PO (ที่ยังไม่ยกเลิก) แล้ว ยกเลิกไม่ได้</summary>
        public static async Task EnsureNotReferencedAsync(IUnitOfWork unitOfWork, int id, string action)
        {
            var orders = (await unitOfWork.PurchaseOrder.GetManyAsync(
                x => x.PURCHASE_REQUEST_ID == id && !x.IS_DELETE && x.DOCUMENT_STATUS_CODE != Common.DocumentStatus.Cancelled,
                x => x.PURCHASE_ORDER_NO)).ToList();

            if (orders.Count > 0)
                throw new ConflictException($"{action}ไม่ได้ เพราะมีใบสั่งซื้ออ้างอิงอยู่: {string.Join(", ", orders.Take(5))}");
        }
    }
}
