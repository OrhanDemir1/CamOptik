using FluentValidation;

namespace Application.Features.ProductUserInfoes.Commands.Delete;

public class DeleteProductUserInfoCommandValidator : AbstractValidator<DeleteProductUserInfoCommand>
{
    public DeleteProductUserInfoCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}