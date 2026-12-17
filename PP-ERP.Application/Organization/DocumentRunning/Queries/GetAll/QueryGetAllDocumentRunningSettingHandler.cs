using MediatR;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.DocumentRunning;

namespace PP_ERP.Application.Organization.DocumentRunning
{
    public class QueryGetAllDocumentRunningSettingHandler : IRequestHandler<QueryGetAllDocumentRunningSetting, IEnumerable<RESULT_DOCUMENT_RUNNING_SETTING_DTO>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public QueryGetAllDocumentRunningSettingHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<RESULT_DOCUMENT_RUNNING_SETTING_DTO>> Handle(QueryGetAllDocumentRunningSetting request, CancellationToken cancellationToken)
        {
            return await DocumentRunningSettingHelper.GetAllAsync(_unitOfWork);
        }
    }
}
