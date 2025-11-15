using NArchitecture.Core.Application.Responses;
using Domain.Enums;

namespace Application.Features.PaymentLogs.Commands.Update;

public class UpdatedPaymentLogResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public int CurrencyId { get; set; }
    public Guid CardBinInfoId { get; set; }
    public int PaymentProviderId { get; set; }
    public string ConversationId { get; set; }
    public string? ProviderTransactionId { get; set; }
    public string PaymentId { get; set; }
    public int InstallmentNumber { get; set; }
    public decimal InstallmentPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal PaidPrice { get; set; }
    public OrderStatus Status { get; set; }
    public bool IsSuccess { get; set; }
    public string? ErrorCode { get; set; }
    public string? ErrorMessage { get; set; }
    public string? RawRequest { get; set; }
    public string? RawResponse { get; set; }
}