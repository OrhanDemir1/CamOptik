using NArchitecture.Core.Application.Responses;

namespace Application.Features.PaymentProviders.Commands.Update;

public class UpdatedPaymentProviderResponse : IResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
}