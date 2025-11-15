namespace Infrastructure.Adapters.PaymentService.Iyzico;
public sealed record CallbackData(
    string Status,
    string PaymentId,
    string ConversationData,
    string ConversationId,
    string MdStatus
    );