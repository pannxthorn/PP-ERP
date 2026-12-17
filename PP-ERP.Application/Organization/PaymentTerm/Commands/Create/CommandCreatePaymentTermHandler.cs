using PP_ERP.Application.Common;
using MediatR;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.PaymentTerm;

namespace PP_ERP.Application.Organization.PaymentTerm
{
    public class CommandCreatePaymentTermHandler : IRequestHandler<CommandCreatePaymentTerm, RESULT_PAYMENT_TERM_DTO>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly IDocumentNumberService _documentNumber;

        public CommandCreatePaymentTermHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IDocumentNumberService documentNumber)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _documentNumber = documentNumber;
        }

        public async Task<RESULT_PAYMENT_TERM_DTO> Handle(CommandCreatePaymentTerm request, CancellationToken cancellationToken)
        {
            var data = request.Data;
            var autoCode = await _documentNumber.IsAutoAsync(DocumentTypes.PaymentTerm, _currentUser.BRANCH_ID);

            // เลขรันถูกจองใน transaction เดียวกับการบันทึก ถ้าบันทึกไม่ผ่าน เลขจะไม่ถูกใช้
            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                if (autoCode)
                {
                    data.PAYMENT_TERM_CODE = await AutoCode.NextAsync(_documentNumber, DocumentTypes.PaymentTerm, _currentUser.BRANCH_ID, _currentUser.USER_ID,
                        code => _unitOfWork.PaymentTerm.AnyAsync(x => x.PAYMENT_TERM_CODE == code && !x.IS_DELETE));
                }

                await PaymentTermHelper.ValidateAsync(_unitOfWork, data, null);

                var now = DateTime.Now;
                var entity = new PAYMENT_TERM
                {
                    PAYMENT_TERM_CODE = string.Empty,
                    PAYMENT_TERM_NAME = string.Empty,
                    IS_DELETE = false,
                    CREATED_BY_ID = _currentUser.USER_ID,
                    CREATED_DATE = now,
                    LAST_UPDATE_ID = _currentUser.USER_ID,
                    LAST_UPDATE_DATE = now,
                    ROW_UN = Guid.NewGuid()
                };
                PaymentTermHelper.Apply(entity, data);

                await _unitOfWork.PaymentTerm.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                return (await PaymentTermHelper.GetResultAsync(_unitOfWork, entity.PAYMENT_TERM_ID))!;
            });
        }
    }
}
