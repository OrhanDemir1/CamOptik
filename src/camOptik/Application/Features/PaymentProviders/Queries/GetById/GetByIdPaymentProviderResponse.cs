using NArchitecture.Core.Application.Responses;

namespace Application.Features.PaymentProviders.Queries.GetById;

public class GetByIdPaymentProviderResponse : IResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
}