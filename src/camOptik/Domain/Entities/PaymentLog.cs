using Domain.Enums;
using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class PaymentLog : Entity<Guid>
{
    public Guid OrderId { get; set; }
    public int CurrencyId { get; set; }
    public Guid CardBinInfoId { get; set; }
    public int PaymentProviderId { get; set; }
    public string ConversationId { get; set; } // Unique id
    public string? ProviderTransactionId { get; set; } // Sağlayıcıdan dönen id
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

    public virtual Order? Order { get; set; }
    public virtual Currency? Currency { get; set; }
    public virtual CardBinInfo? CardBinInfo { get; set; }
    public virtual PaymentProvider? PaymentProvider { get; set; }
    


    public PaymentLog()
    {
    }

    public PaymentLog(Guid orderId, int currencyId, Guid cardBinInfoId,
        int paymentProviderId, string conversationId, string? providerTransactionId,
        string paymentId, int installmentNumber, decimal installmentPrice, decimal totalPrice, 
        decimal paidPrice, OrderStatus status, bool isSuccess, string? errorCode, 
        string? errorMessage, string? rawRequest, string? rawResponse
        ) : this()
    {
        OrderId = orderId;
        CurrencyId = currencyId;
        CardBinInfoId = cardBinInfoId;
        PaymentProviderId = paymentProviderId;
        ConversationId = conversationId;
        ProviderTransactionId = providerTransactionId;
        PaymentId = paymentId;
        InstallmentNumber = installmentNumber;
        InstallmentPrice = installmentPrice;
        TotalPrice = totalPrice;
        PaidPrice = paidPrice;
        Status = status;
        IsSuccess = isSuccess;
        ErrorCode = errorCode;
        ErrorMessage = errorMessage;
        RawRequest = rawRequest;
        RawResponse = rawResponse;
    }
}
