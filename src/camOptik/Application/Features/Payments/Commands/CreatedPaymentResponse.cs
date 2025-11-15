using NArchitecture.Core.Application.Responses;

namespace Application.Features.Payments.Commands;
public class CreatedPaymentResponse : IResponse
{
    public string PaymentHTML { get; set; }
}
