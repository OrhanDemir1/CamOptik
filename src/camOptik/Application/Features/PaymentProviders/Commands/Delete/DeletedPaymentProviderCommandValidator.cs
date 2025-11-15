using FluentValidation;

namespace Application.Features.PaymentProviders.Commands.Delete;

public class DeletePaymentProviderCommandValidator : AbstractValidator<DeletePaymentProviderCommand>
{
    public DeletePaymentProviderCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}