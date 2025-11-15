using FluentValidation;

namespace Application.Features.ProductUserInfoes.Commands.Create;

public class CreateProductUserInfoCommandValidator : AbstractValidator<CreateProductUserInfoCommand>
{
    public CreateProductUserInfoCommandValidator()
    {
        RuleFor(c => c.ProductId).NotEmpty();
        RuleFor(c => c.Description).NotEmpty();
        RuleFor(c => c.SecurityWarning).NotEmpty();
        RuleFor(c => c.InstructionForUse).NotEmpty();
    }
}