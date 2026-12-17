using System.Linq.Expressions;
using PP_ERP.Application.Exceptions;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.Customer;

namespace PP_ERP.Application.Organization.Customer
{
    /// <summary>
    /// งานที่ใช้ร่วมกันระหว่าง handler ของ CUSTOMER: ตรวจข้อมูล, คัดลอกค่าจาก PARAM และ map เป็น DTO
    /// </summary>
    internal static class CustomerHelper
    {
        public static readonly Expression<Func<CUSTOMER, RESULT_CUSTOMER_DTO>> Projection = x => new RESULT_CUSTOMER_DTO
        {
            CUSTOMER_ID = x.CUSTOMER_ID,
            CUSTOMER_CODE = x.CUSTOMER_CODE,
            CUSTOMER_NAME = x.CUSTOMER_NAME,
            CUSTOMER_NAME_ENG = x.CUSTOMER_NAME_ENG,
            CUSTOMER_FULLNAME = x.CUSTOMER_FULLNAME,
            CUSTOMER_FULLNAME_ENG = x.CUSTOMER_FULLNAME_ENG,
            TITLE_ID = x.TITLE_ID,
            TAX_NO = x.TAX_NO,
            TAX_BRANCH_NO = x.TAX_BRANCH_NO,
            CONTACT_NAME = x.CONTACT_NAME,
            PHONE = x.PHONE,
            EMAIL = x.EMAIL,
            ADDRESS = x.ADDRESS,
            PAYMENT_TERM_ID = x.PAYMENT_TERM_ID,
            CREDIT_LIMIT = x.CREDIT_LIMIT,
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

        public static async Task ValidateAsync(IUnitOfWork unitOfWork, PARAM_CUSTOMER_DTO data, int? excludeId)
        {
            if (string.IsNullOrWhiteSpace(data.CUSTOMER_CODE))
                throw new ValidationException("กรุณาระบุ CUSTOMER_CODE");

            if (string.IsNullOrWhiteSpace(data.CUSTOMER_NAME))
                throw new ValidationException("กรุณาระบุ CUSTOMER_NAME");

            if (data.CREDIT_LIMIT < 0)
                throw new ValidationException("CREDIT_LIMIT ต้องไม่ติดลบ");

            var code = data.CUSTOMER_CODE!.Trim();
            var duplicated = await unitOfWork.Customer.AnyAsync(x =>
                x.CUSTOMER_CODE == code && !x.IS_DELETE && (excludeId == null || x.CUSTOMER_ID != excludeId));
            if (duplicated)
                throw new ConflictException($"รหัสลูกค้า '{code}' มีอยู่แล้ว");

            if (data.TITLE_ID.HasValue && !await unitOfWork.FlexItem.AnyAsync(x => x.FLEX_ITEM_ID == data.TITLE_ID.Value && x.IS_ACTIVE && !x.IS_DELETE))
                throw new ValidationException("ไม่พบคำนำหน้าที่เลือก");

            if (data.PAYMENT_TERM_ID.HasValue && !await unitOfWork.PaymentTerm.AnyAsync(x => x.PAYMENT_TERM_ID == data.PAYMENT_TERM_ID.Value && x.IS_ACTIVE && !x.IS_DELETE))
                throw new ValidationException("ไม่พบเงื่อนไขการชำระเงินที่เลือก");
        }

        public static async Task EnsureCanDeleteAsync(IUnitOfWork unitOfWork, int id)
        {
            await Task.CompletedTask;
        }

        public static void Apply(CUSTOMER entity, PARAM_CUSTOMER_DTO data)
        {
            entity.CUSTOMER_CODE = data.CUSTOMER_CODE!.Trim();
            entity.CUSTOMER_NAME = data.CUSTOMER_NAME!.Trim();
            entity.CUSTOMER_NAME_ENG = string.IsNullOrWhiteSpace(data.CUSTOMER_NAME_ENG) ? null : data.CUSTOMER_NAME_ENG.Trim();
            entity.CUSTOMER_FULLNAME = string.IsNullOrWhiteSpace(data.CUSTOMER_FULLNAME) ? null : data.CUSTOMER_FULLNAME.Trim();
            entity.CUSTOMER_FULLNAME_ENG = string.IsNullOrWhiteSpace(data.CUSTOMER_FULLNAME_ENG) ? null : data.CUSTOMER_FULLNAME_ENG.Trim();
            entity.TITLE_ID = data.TITLE_ID;
            entity.TAX_NO = string.IsNullOrWhiteSpace(data.TAX_NO) ? null : data.TAX_NO.Trim();
            entity.TAX_BRANCH_NO = string.IsNullOrWhiteSpace(data.TAX_BRANCH_NO) ? null : data.TAX_BRANCH_NO.Trim();
            entity.CONTACT_NAME = string.IsNullOrWhiteSpace(data.CONTACT_NAME) ? null : data.CONTACT_NAME.Trim();
            entity.PHONE = string.IsNullOrWhiteSpace(data.PHONE) ? null : data.PHONE.Trim();
            entity.EMAIL = string.IsNullOrWhiteSpace(data.EMAIL) ? null : data.EMAIL.Trim();
            entity.ADDRESS = string.IsNullOrWhiteSpace(data.ADDRESS) ? null : data.ADDRESS.Trim();
            entity.PAYMENT_TERM_ID = data.PAYMENT_TERM_ID;
            entity.CREDIT_LIMIT = data.CREDIT_LIMIT;
            entity.COMMENTS = string.IsNullOrWhiteSpace(data.COMMENTS) ? null : data.COMMENTS.Trim();
            entity.IS_ACTIVE = data.IS_ACTIVE;
        }

        public static async Task<RESULT_CUSTOMER_DTO?> GetResultAsync(IUnitOfWork unitOfWork, int id)
        {
            var rows = await unitOfWork.Customer.GetManyAsync(x => x.CUSTOMER_ID == id && !x.IS_DELETE, Projection);
            return rows.FirstOrDefault();
        }
    }
}
