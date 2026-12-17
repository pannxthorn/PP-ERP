using System.Linq.Expressions;
using PP_ERP.Application.Exceptions;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.Uom;

namespace PP_ERP.Application.Organization.Uom
{
    /// <summary>
    /// งานที่ใช้ร่วมกันระหว่าง handler ของ UOM: ตรวจข้อมูล, คัดลอกค่าจาก PARAM และ map เป็น DTO
    /// </summary>
    internal static class UomHelper
    {
        public static readonly Expression<Func<UOM, RESULT_UOM_DTO>> Projection = x => new RESULT_UOM_DTO
        {
            UOM_ID = x.UOM_ID,
            UOM_CODE = x.UOM_CODE,
            UOM_NAME = x.UOM_NAME,
            UOM_NAME_ENG = x.UOM_NAME_ENG,
            COMMENTS = x.COMMENTS,
            IS_ACTIVE = x.IS_ACTIVE,
            IS_DELETE = x.IS_DELETE,
            CREATED_BY_ID = x.CREATED_BY_ID,
            CREATED_DATE = x.CREATED_DATE,
            LAST_UPDATE_ID = x.LAST_UPDATE_ID,
            LAST_UPDATE_DATE = x.LAST_UPDATE_DATE,
            ROW_UN = x.ROW_UN
        };

        public static async Task ValidateAsync(IUnitOfWork unitOfWork, PARAM_UOM_DTO data, int? excludeId)
        {
            if (string.IsNullOrWhiteSpace(data.UOM_CODE))
                throw new ValidationException("กรุณาระบุรหัสหน่วยนับ");

            if (string.IsNullOrWhiteSpace(data.UOM_NAME))
                throw new ValidationException("กรุณาระบุชื่อหน่วยนับ");

            var code = data.UOM_CODE!.Trim();
            var duplicated = await unitOfWork.Uom.AnyAsync(x =>
                x.UOM_CODE == code && !x.IS_DELETE && (excludeId == null || x.UOM_ID != excludeId));
            if (duplicated)
                throw new ConflictException($"รหัสหน่วยนับ '{code}' มีอยู่แล้ว");
        }

        public static async Task EnsureCanDeleteAsync(IUnitOfWork unitOfWork, int id)
        {
            if (await unitOfWork.Product.AnyAsync(x => x.UOM_ID == id && !x.IS_DELETE))
                throw new ConflictException("ลบไม่ได้ เพราะมีสินค้าใช้หน่วยนับนี้อยู่");

            await Task.CompletedTask;
        }

        public static void Apply(UOM entity, PARAM_UOM_DTO data)
        {
            entity.UOM_CODE = data.UOM_CODE!.Trim();
            entity.UOM_NAME = data.UOM_NAME!.Trim();
            entity.UOM_NAME_ENG = string.IsNullOrWhiteSpace(data.UOM_NAME_ENG) ? null : data.UOM_NAME_ENG.Trim();
            entity.COMMENTS = string.IsNullOrWhiteSpace(data.COMMENTS) ? null : data.COMMENTS.Trim();
            entity.IS_ACTIVE = data.IS_ACTIVE;
        }

        public static async Task<RESULT_UOM_DTO?> GetResultAsync(IUnitOfWork unitOfWork, int id)
        {
            var rows = await unitOfWork.Uom.GetManyAsync(x => x.UOM_ID == id && !x.IS_DELETE, Projection);
            return rows.FirstOrDefault();
        }
    }
}
