using MediatR;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.DocumentRunning;

namespace PP_ERP.Application.Organization.DocumentRunning
{
    public class CommandUpdateDocumentRunningSettingHandler : IRequestHandler<CommandUpdateDocumentRunningSetting, RESULT_DOCUMENT_RUNNING_SETTING_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CommandUpdateDocumentRunningSettingHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<RESULT_DOCUMENT_RUNNING_SETTING_DTO?> Handle(CommandUpdateDocumentRunningSetting request, CancellationToken cancellationToken)
        {
            var type = DocumentRunningCatalog.Find(request.DOCUMENT_TYPE);
            if (type == null) return null;

            var data = request.Data;
            DocumentRunningSettingHelper.Validate(type, data);

            var now = DateTime.Now;
            var entity = await _unitOfWork.DocumentRunningSetting.GetAsync(x => x.DOCUMENT_TYPE == type.DOCUMENT_TYPE && !x.IS_DELETE);
            var isNew = entity == null;
            entity ??= new DOCUMENT_RUNNING_SETTING
            {
                DOCUMENT_TYPE = type.DOCUMENT_TYPE,
                FORMAT = string.Empty,
                RESET_TYPE = string.Empty,
                IS_ACTIVE = true,
                IS_DELETE = false,
                CREATED_BY_ID = _currentUser.USER_ID,
                CREATED_DATE = now,
                ROW_UN = Guid.NewGuid()
            };

            entity.IS_AUTO = data.IS_AUTO;
            entity.PREFIX = string.IsNullOrWhiteSpace(data.PREFIX) ? null : data.PREFIX.Trim();
            entity.FORMAT = data.FORMAT.Trim();
            entity.RUNNING_LENGTH = data.RUNNING_LENGTH;
            entity.RESET_TYPE = data.RESET_TYPE;
            entity.LAST_UPDATE_ID = _currentUser.USER_ID;
            entity.LAST_UPDATE_DATE = now;

            if (isNew)
                await _unitOfWork.DocumentRunningSetting.AddAsync(entity);
            else
                _unitOfWork.DocumentRunningSetting.Update(entity);

            await _unitOfWork.SaveChangesAsync();

            return DocumentRunningSettingHelper.ToResult(type, entity);
        }
    }
}
