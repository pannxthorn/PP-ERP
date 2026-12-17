using MediatR;
using PP_ERP.DTO.DocumentRunning;

namespace PP_ERP.Application.Organization.DocumentRunning
{
    /// <summary>บันทึกการตั้งค่าเลขรันของประเภทนั้น (สร้างแถวใหม่ถ้ายังไม่เคยตั้งค่า)</summary>
    public class CommandUpdateDocumentRunningSetting : IRequest<RESULT_DOCUMENT_RUNNING_SETTING_DTO?>
    {
        public required string DOCUMENT_TYPE { get; set; }
        public required PARAM_DOCUMENT_RUNNING_SETTING_DTO Data { get; set; }
    }
}
