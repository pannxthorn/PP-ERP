using MediatR;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.PaymentTerm;

namespace PP_ERP.Application.Organization.PaymentTerm
{
    public class QueryGetAllPaymentTermHandler : IRequestHandler<QueryGetAllPaymentTerm, IEnumerable<RESULT_PAYMENT_TERM_DTO>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public QueryGetAllPaymentTermHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<RESULT_PAYMENT_TERM_DTO>> Handle(QueryGetAllPaymentTerm request, CancellationToken cancellationToken)
        {
            var includeInactive = request.INCLUDE_INACTIVE;
            var rows = await _unitOfWork.PaymentTerm.GetManyAsync(
                x => !x.IS_DELETE && (includeInactive || x.IS_ACTIVE),
                PaymentTermHelper.Projection);

            return rows.OrderBy(x => x.PAYMENT_TERM_CODE).ToList();
        }
    }
}
