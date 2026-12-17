using MediatR;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.Customer;

namespace PP_ERP.Application.Organization.Customer
{
    public class QueryGetAllCustomerHandler : IRequestHandler<QueryGetAllCustomer, IEnumerable<RESULT_CUSTOMER_DTO>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public QueryGetAllCustomerHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<RESULT_CUSTOMER_DTO>> Handle(QueryGetAllCustomer request, CancellationToken cancellationToken)
        {
            var includeInactive = request.INCLUDE_INACTIVE;
            var rows = await _unitOfWork.Customer.GetManyAsync(
                x => !x.IS_DELETE && (includeInactive || x.IS_ACTIVE),
                CustomerHelper.Projection);

            return rows.OrderBy(x => x.CUSTOMER_CODE).ToList();
        }
    }
}
