using NArchitecture.Core.Application.Responses;

namespace Application.Features.PaymentLogs.Commands.Delete;

public class DeletedPaymentLogResponse : IResponse
{
    public Guid Id { get; set; }
}