using FluentValidation;

namespace Application.Features.ProductColors.Commands.Create;

public class CreateProductColorCommandValidator : AbstractValidator<CreateProductColorCommand>
{
    public CreateProductColorCommandValidator()
    {
        RuleFor(c => c.ColorId).NotEmpty();
    }
}