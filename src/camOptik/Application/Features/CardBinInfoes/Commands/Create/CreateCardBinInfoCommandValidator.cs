using FluentValidation;

namespace Application.Features.CardBinInfoes.Commands.Create;

public class CreateCardBinInfoCommandValidator : AbstractValidator<CreateCardBinInfoCommand>
{
    public CreateCardBinInfoCommandValidator()
    {
        RuleFor(c => c.BankName).NotEmpty();
        RuleFor(c => c.CardFamilyName).NotEmpty();
    }
}