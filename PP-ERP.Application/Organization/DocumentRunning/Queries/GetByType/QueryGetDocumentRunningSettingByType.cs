using MediatR;
using PP_ERP.DTO.DocumentRunning;

namespace PP_ERP.Application.Organization.DocumentRunning
{
    public class QueryGetDocumentRunningSettingByType : IRequest<RESULT_DOCUMENT_RUNNING_SETTING_DTO?>
    {
        public required string DOCUMENT_TYPE { get; set; }
    }
}
