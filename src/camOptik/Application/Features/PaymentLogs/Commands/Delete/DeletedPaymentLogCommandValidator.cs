using FluentValidation;

namespace Application.Features.PaymentLogs.Commands.Delete;

public class DeletePaymentLogCommandValidator : AbstractValidator<DeletePaymentLogCommand>
{
    public DeletePaymentLogCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}