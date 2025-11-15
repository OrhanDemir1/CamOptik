using FluentValidation;

namespace Application.Features.CardBinInfoes.Commands.Delete;

public class DeleteCardBinInfoCommandValidator : AbstractValidator<DeleteCardBinInfoCommand>
{
    public DeleteCardBinInfoCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}