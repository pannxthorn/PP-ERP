using System.Linq.Expressions;
using PP_ERP.Application.Exceptions;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.Vendor;

namespace PP_ERP.Application.Organization.Vendor
{
    /// <summary>
    /// งานที่ใช้ร่วมกันระหว่าง handler ของ VENDOR: ตรวจข้อมูล, คัดลอกค่าจาก PARAM และ map เป็น DTO
    /// </summary>
    internal static class VendorHelper
    {
        public static readonly Expression<Func<VENDOR, RESULT_VENDOR_DTO>> Projection = x => new RESULT_VENDOR_DTO
        {
            VENDOR_ID = x.VENDOR_ID,
            VENDOR_CODE = x.VENDOR_CODE,
            VENDOR_NAME = x.VENDOR_NAME,
            VENDOR_NAME_ENG = x.VENDOR_NAME_ENG,
            VENDOR_FULLNAME = x.VENDOR_FULLNAME,
            VENDOR_FULLNAME_ENG = x.VENDOR_FULLNAME_ENG,
            TITLE_ID = x.TITLE_ID,
            TAX_NO = x.TAX_NO,
            TAX_BRANCH_NO = x.TAX_BRANCH_NO,
            CONTACT_NAME = x.CONTACT_NAME,
            PHONE = x.PHONE,
            EMAIL = x.EMAIL,
            ADDRESS = x.ADDRESS,
            PAYMENT_TERM_ID = x.PAYMENT_TERM_ID,
            COMMENTS = x.COMMENTS,
            TITLE_NAME = x.TITLE.FLEX_ITEM_NAME,
            PAYMENT_TERM_NAME = x.PAYMENT_TERM.PAYMENT_TERM_NAME,
            IS_ACTIVE = x.IS_ACTIVE,
            IS_DELETE = x.IS_DELETE,
            CREATED_BY_ID = x.CREATED_BY_ID,
            CREATED_DATE = x.CREATED_DATE,
            LAST_UPDATE_ID = x.LAST_UPDATE_ID,
            LAST_UPDATE_DATE = x.LAST_UPDATE_DATE,
            ROW_UN = x.ROW_UN
        };

        public static async Task ValidateAsync(IUnitOfWork unitOfWork, PARAM_VENDOR_DTO data, int? excludeId)
        {
            if (string.IsNullOrWhiteSpace(data.VENDOR_CODE))
                throw new ValidationException("กรุณาระบุรหัสผู้ขาย");

            if (string.IsNullOrWhiteSpace(data.VENDOR_NAME))
                throw new ValidationException("กรุณาระบุชื่อผู้ขาย");

            var code = data.VENDOR_CODE!.Trim();
            var duplicated = await unitOfWork.Vendor.AnyAsync(x =>
                x.VENDOR_CODE == code && !x.IS_DELETE && (excludeId == null || x.VENDOR_ID != excludeId));
            if (duplicated)
                throw new ConflictException($"รหัสผู้ขาย '{code}' มีอยู่แล้ว");

            if (data.TITLE_ID.HasValue && !await unitOfWork.FlexItem.AnyAsync(x => x.FLEX_ITEM_ID == data.TITLE_ID.Value && x.IS_ACTIVE && !x.IS_DELETE))
                throw new ValidationException("ไม่พบคำนำหน้าที่เลือก");

            if (data.PAYMENT_TERM_ID.HasValue && !await unitOfWork.PaymentTerm.AnyAsync(x => x.PAYMENT_TERM_ID == data.PAYMENT_TERM_ID.Value && x.IS_ACTIVE && !x.IS_DELETE))
                throw new ValidationException("ไม่พบเงื่อนไขการชำระเงินที่เลือก");
        }

        public static async Task EnsureCanDeleteAsync(IUnitOfWork unitOfWork, int id)
        {
            var used = await unitOfWork.PurchaseOrder.AnyAsync(x => x.VENDOR_ID == id && !x.IS_DELETE)
                       || await unitOfWork.GoodsReceipt.AnyAsync(x => x.VENDOR_ID == id && !x.IS_DELETE);
            if (used)
                throw new ConflictException("ลบผู้ขายไม่ได้ เพราะมีใบสั่งซื้อหรือใบรับสินค้าใช้งานอยู่ (ปิดใช้งานแทนได้)");
        }

        public static void Apply(VENDOR entity, PARAM_VENDOR_DTO data)
        {
            entity.VENDOR_CODE = data.VENDOR_CODE!.Trim();
            entity.VENDOR_NAME = data.VENDOR_NAME!.Trim();
            entity.VENDOR_NAME_ENG = string.IsNullOrWhiteSpace(data.VENDOR_NAME_ENG) ? null : data.VENDOR_NAME_ENG.Trim();
            entity.VENDOR_FULLNAME = string.IsNullOrWhiteSpace(data.VENDOR_FULLNAME) ? null : data.VENDOR_FULLNAME.Trim();
            entity.VENDOR_FULLNAME_ENG = string.IsNullOrWhiteSpace(data.VENDOR_FULLNAME_ENG) ? null : data.VENDOR_FULLNAME_ENG.Trim();
            entity.TITLE_ID = data.TITLE_ID;
            entity.TAX_NO = string.IsNullOrWhiteSpace(data.TAX_NO) ? null : data.TAX_NO.Trim();
            entity.TAX_BRANCH_NO = string.IsNullOrWhiteSpace(data.TAX_BRANCH_NO) ? null : data.TAX_BRANCH_NO.Trim();
            entity.CONTACT_NAME = string.IsNullOrWhiteSpace(data.CONTACT_NAME) ? null : data.CONTACT_NAME.Trim();
            entity.PHONE = string.IsNullOrWhiteSpace(data.PHONE) ? null : data.PHONE.Trim();
            entity.EMAIL = string.IsNullOrWhiteSpace(data.EMAIL) ? null : data.EMAIL.Trim();
            entity.ADDRESS = string.IsNullOrWhiteSpace(data.ADDRESS) ? null : data.ADDRESS.Trim();
            entity.PAYMENT_TERM_ID = data.PAYMENT_TERM_ID;
            entity.COMMENTS = string.IsNullOrWhiteSpace(data.COMMENTS) ? null : data.COMMENTS.Trim();
            entity.IS_ACTIVE = data.IS_ACTIVE;
        }

        public static async Task<RESULT_VENDOR_DTO?> GetResultAsync(IUnitOfWork unitOfWork, int id)
        {
            var rows = await unitOfWork.Vendor.GetManyAsync(x => x.VENDOR_ID == id && !x.IS_DELETE, Projection);
            return rows.FirstOrDefault();
        }
    }
}
