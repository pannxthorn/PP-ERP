using System.Linq.Expressions;
using PP_ERP.Application.Exceptions;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.PaymentTerm;

namespace PP_ERP.Application.Organization.PaymentTerm
{
    /// <summary>
    /// งานที่ใช้ร่วมกันระหว่าง handler ของ PAYMENT_TERM: ตรวจข้อมูล, คัดลอกค่าจาก PARAM และ map เป็น DTO
    /// </summary>
    internal static class PaymentTermHelper
    {
        public static readonly Expression<Func<PAYMENT_TERM, RESULT_PAYMENT_TERM_DTO>> Projection = x => new RESULT_PAYMENT_TERM_DTO
        {
            PAYMENT_TERM_ID = x.PAYMENT_TERM_ID,
            PAYMENT_TERM_CODE = x.PAYMENT_TERM_CODE,
            PAYMENT_TERM_NAME = x.PAYMENT_TERM_NAME,
            CREDIT_DAYS = x.CREDIT_DAYS,
            COMMENTS = x.COMMENTS,
            IS_ACTIVE = x.IS_ACTIVE,
            IS_DELETE = x.IS_DELETE,
            CREATED_BY_ID = x.CREATED_BY_ID,
            CREATED_DATE = x.CREATED_DATE,
            LAST_UPDATE_ID = x.LAST_UPDATE_ID,
            LAST_UPDATE_DATE = x.LAST_UPDATE_DATE,
            ROW_UN = x.ROW_UN
        };

        public static async Task ValidateAsync(IUnitOfWork unitOfWork, PARAM_PAYMENT_TERM_DTO data, int? excludeId)
        {
            if (string.IsNullOrWhiteSpace(data.PAYMENT_TERM_CODE))
                throw new ValidationException("กรุณาระบุรหัสเงื่อนไขการชำระเงิน");

            if (string.IsNullOrWhiteSpace(data.PAYMENT_TERM_NAME))
                throw new ValidationException("กรุณาระบุชื่อเงื่อนไขการชำระเงิน");

            if (data.CREDIT_DAYS < 0)
                throw new ValidationException("จำนวนวันเครดิตต้องไม่ติดลบ");

            var code = data.PAYMENT_TERM_CODE!.Trim();
            var duplicated = await unitOfWork.PaymentTerm.AnyAsync(x =>
                x.PAYMENT_TERM_CODE == code && !x.IS_DELETE && (excludeId == null || x.PAYMENT_TERM_ID != excludeId));
            if (duplicated)
                throw new ConflictException($"รหัสเงื่อนไขการชำระเงิน '{code}' มีอยู่แล้ว");
        }

        public static async Task EnsureCanDeleteAsync(IUnitOfWork unitOfWork, int id)
        {
            if (await unitOfWork.Vendor.AnyAsync(x => x.PAYMENT_TERM_ID == id && !x.IS_DELETE))
                throw new ConflictException("ลบไม่ได้ เพราะมีผู้ขายใช้เงื่อนไขการชำระเงินนี้อยู่");

            if (await unitOfWork.Customer.AnyAsync(x => x.PAYMENT_TERM_ID == id && !x.IS_DELETE))
                throw new ConflictException("ลบไม่ได้ เพราะมีลูกค้าใช้เงื่อนไขการชำระเงินนี้อยู่");

            await Task.CompletedTask;
        }

        public static void Apply(PAYMENT_TERM entity, PARAM_PAYMENT_TERM_DTO data)
        {
            entity.PAYMENT_TERM_CODE = data.PAYMENT_TERM_CODE!.Trim();
            entity.PAYMENT_TERM_NAME = data.PAYMENT_TERM_NAME!.Trim();
            entity.CREDIT_DAYS = data.CREDIT_DAYS;
            entity.COMMENTS = string.IsNullOrWhiteSpace(data.COMMENTS) ? null : data.COMMENTS.Trim();
            entity.IS_ACTIVE = data.IS_ACTIVE;
        }

        public static async Task<RESULT_PAYMENT_TERM_DTO?> GetResultAsync(IUnitOfWork unitOfWork, int id)
        {
            var rows = await unitOfWork.PaymentTerm.GetManyAsync(x => x.PAYMENT_TERM_ID == id && !x.IS_DELETE, Projection);
            return rows.FirstOrDefault();
        }
    }
}
