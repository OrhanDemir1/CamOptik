using FluentValidation;

namespace Application.Features.PaymentLogs.Commands.Update;

public class UpdatePaymentLogCommandValidator : AbstractValidator<UpdatePaymentLogCommand>
{
    public UpdatePaymentLogCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.OrderId).NotEmpty();
        RuleFor(c => c.CurrencyId).NotEmpty();
        RuleFor(c => c.CardBinInfoId).NotEmpty();
        RuleFor(c => c.PaymentProviderId).NotEmpty();
        RuleFor(c => c.ConversationId).NotEmpty();
        RuleFor(c => c.PaymentId).NotEmpty();
        RuleFor(c => c.InstallmentNumber).NotEmpty();
        RuleFor(c => c.InstallmentPrice).NotEmpty();
        RuleFor(c => c.TotalPrice).NotEmpty();
        RuleFor(c => c.PaidPrice).NotEmpty();
        RuleFor(c => c.Status).NotEmpty();
        RuleFor(c => c.IsSuccess).NotEmpty();
    }
}