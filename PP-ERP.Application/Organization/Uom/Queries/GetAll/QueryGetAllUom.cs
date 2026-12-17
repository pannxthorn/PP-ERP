using MediatR;
using PP_ERP.DTO.Uom;

namespace PP_ERP.Application.Organization.Uom
{
    public class QueryGetAllUom : IRequest<IEnumerable<RESULT_UOM_DTO>>
    {
        /// <summary>true = แสดงรายการที่ปิดใช้งาน (IS_ACTIVE = false) ด้วย</summary>
        public bool INCLUDE_INACTIVE { get; set; }
    }
}
