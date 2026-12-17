using PP_ERP.DTO.BaseDTO;
using PP_ERP.DTO.DocumentRunning;
using PP_ERP.WEB.Services.Base;

namespace PP_ERP.WEB.Services.DocumentRunning
{
    public class DocumentRunningService : BaseService
    {
        public DocumentRunningService(RestCommon rest, IConfiguration configuration)
            : base(rest, configuration)
        {
        }

        public async Task<RESULT_REST_RESPONSE<List<RESULT_DOCUMENT_RUNNING_SETTING_DTO>>> GetAllSetting()
        {
            return await Get<List<RESULT_DOCUMENT_RUNNING_SETTING_DTO>>("api/documentrunning");
        }

        public async Task<RESULT_REST_RESPONSE<RESULT_DOCUMENT_RUNNING_SETTING_DTO>> GetSetting(string type)
        {
            return await Get<RESULT_DOCUMENT_RUNNING_SETTING_DTO>($"api/documentrunning/{Uri.EscapeDataString(type)}");
        }

        public async Task<RESULT_REST_RESPONSE<RESULT_DOCUMENT_RUNNING_SETTING_DTO>> UpdateSetting(string type, PARAM_DOCUMENT_RUNNING_SETTING_DTO data)
        {
            return await Put<RESULT_DOCUMENT_RUNNING_SETTING_DTO>($"api/documentrunning/{Uri.EscapeDataString(type)}", data);
        }

        /// <summary>
        /// true = ประเภทนี้ให้ระบบสร้างรหัสเอง หน้า Info ต้องปิดช่อง Code
        /// ถ้าเรียก API ไม่สำเร็จ ถือว่าไม่ auto (API จะบังคับใช้เลขอัตโนมัติตอนบันทึกอยู่แล้ว)
        /// </summary>
        public async Task<bool> IsAuto(string type)
        {
            var response = await Get<bool>($"api/documentrunning/{Uri.EscapeDataString(type)}/auto");
            return response.IS_SUCCESS && response.DATA;
        }
    }
}
