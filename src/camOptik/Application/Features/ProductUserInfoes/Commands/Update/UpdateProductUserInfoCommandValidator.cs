using FluentValidation;

namespace Application.Features.ProductUserInfoes.Commands.Update;

public class UpdateProductUserInfoCommandValidator : AbstractValidator<UpdateProductUserInfoCommand>
{
    public UpdateProductUserInfoCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.ProductId).NotEmpty();
        RuleFor(c => c.Description).NotEmpty();
        RuleFor(c => c.SecurityWarning).NotEmpty();
        RuleFor(c => c.InstructionForUse).NotEmpty();
    }
}