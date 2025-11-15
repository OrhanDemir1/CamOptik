using FluentValidation;

namespace Application.Features.Currencies.Commands.Create;

public class CreateCurrencyCommandValidator : AbstractValidator<CreateCurrencyCommand>
{
    public CreateCurrencyCommandValidator()
    {
        RuleFor(c => c.Name).NotEmpty();
        RuleFor(c => c.Symbol).NotEmpty();
    }
}