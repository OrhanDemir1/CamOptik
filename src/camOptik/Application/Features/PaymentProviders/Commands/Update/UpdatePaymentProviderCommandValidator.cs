using FluentValidation;

namespace Application.Features.PaymentProviders.Commands.Update;

public class UpdatePaymentProviderCommandValidator : AbstractValidator<UpdatePaymentProviderCommand>
{
    public UpdatePaymentProviderCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.Name).NotEmpty();
        RuleFor(c => c.Code).NotEmpty();
    }
}