using MediatR;
using PP_ERP.DTO.DocumentRunning;

namespace PP_ERP.Application.Organization.DocumentRunning
{
    public class QueryGetAllDocumentRunningSetting : IRequest<IEnumerable<RESULT_DOCUMENT_RUNNING_SETTING_DTO>>
    {
    }
}
