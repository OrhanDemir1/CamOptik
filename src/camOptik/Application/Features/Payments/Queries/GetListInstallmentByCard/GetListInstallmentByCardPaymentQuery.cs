using Application.Services.PaymentService;
using MediatR;
using NArchitecture.Core.Application.Pipelines.Authorization;
using static Application.Features.Payments.Constants.PaymentsOperationClaims;

namespace Application.Features.Payments.Queries.GetListInstallmentByCard;
public class GetListInstallmentByCardPaymentQuery : IRequest<List<GetListInstallmentByCardResponse>>, ISecuredRequest
{
    public required string BinNumber { get; set; }
    public required decimal Price { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetListInstallmentByCardPaymentDynamicQueryHandler : IRequestHandler<GetListInstallmentByCardPaymentQuery, List<GetListInstallmentByCardResponse>>
    {
        private readonly IPaymentService _paymentService;

        public GetListInstallmentByCardPaymentDynamicQueryHandler(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        public async Task<List<GetListInstallmentByCardResponse>> Handle(
            GetListInstallmentByCardPaymentQuery request,
            CancellationToken cancellationToken
            )
        {
             return await _paymentService.GetInstallments(request.BinNumber, request.Price);
        }
    }
}
