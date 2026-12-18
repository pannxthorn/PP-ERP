using MediatR;
using PP_ERP.Application.Common;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;

namespace PP_ERP.Application.Organization.PurchaseRequest
{
    public class CommandDeletePurchaseRequestHandler : IRequestHandler<CommandDeletePurchaseRequest, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CommandDeletePurchaseRequestHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<bool> Handle(CommandDeletePurchaseRequest request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            var entity = await PurchaseRequestHelper.LoadAsync(_unitOfWork, request.PURCHASE_REQUEST_ID, companyId, branchId);
            if (entity == null) return false;

            PurchaseCommon.EnsureStatus(entity, "ลบใบขอซื้อ", DocumentStatus.Draft);

            var now = DateTime.Now;
            entity.IS_DELETE = true;
            entity.IS_ACTIVE = false;
            entity.LAST_UPDATE_ID = _currentUser.USER_ID;
            entity.LAST_UPDATE_DATE = now;
            foreach (var line in entity.LINES.Where(l => !l.IS_DELETE))
            {
                line.IS_DELETE = true;
                line.IS_ACTIVE = false;
                line.LAST_UPDATE_ID = _currentUser.USER_ID;
                line.LAST_UPDATE_DATE = now;
            }

            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
