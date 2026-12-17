using MediatR;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.DocumentRunning;

namespace PP_ERP.Application.Organization.DocumentRunning
{
    public class QueryGetDocumentRunningSettingByTypeHandler : IRequestHandler<QueryGetDocumentRunningSettingByType, RESULT_DOCUMENT_RUNNING_SETTING_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;

        public QueryGetDocumentRunningSettingByTypeHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<RESULT_DOCUMENT_RUNNING_SETTING_DTO?> Handle(QueryGetDocumentRunningSettingByType request, CancellationToken cancellationToken)
        {
            var type = DocumentRunningCatalog.Find(request.DOCUMENT_TYPE);
            if (type == null) return null;

            var saved = await _unitOfWork.DocumentRunningSetting.GetAsync(x => x.DOCUMENT_TYPE == type.DOCUMENT_TYPE && !x.IS_DELETE);
            return DocumentRunningSettingHelper.ToResult(type, saved);
        }
    }
}
