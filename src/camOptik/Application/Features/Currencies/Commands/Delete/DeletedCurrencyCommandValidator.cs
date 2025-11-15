using FluentValidation;

namespace Application.Features.Currencies.Commands.Delete;

public class DeleteCurrencyCommandValidator : AbstractValidator<DeleteCurrencyCommand>
{
    public DeleteCurrencyCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}