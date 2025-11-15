using NArchitecture.Core.Application.Responses;

namespace Application.Features.PaymentProviders.Commands.Delete;

public class DeletedPaymentProviderResponse : IResponse
{
    public int Id { get; set; }
}