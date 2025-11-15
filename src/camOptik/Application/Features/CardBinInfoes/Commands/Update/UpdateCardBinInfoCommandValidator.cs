using FluentValidation;

namespace Application.Features.CardBinInfoes.Commands.Update;

public class UpdateCardBinInfoCommandValidator : AbstractValidator<UpdateCardBinInfoCommand>
{
    public UpdateCardBinInfoCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.BankName).NotEmpty();
        RuleFor(c => c.CardFamilyName).NotEmpty();
    }
}