using FluentValidation;

namespace Application.Features.ProductDegrades.Commands.Create;

public class CreateProductDegradeCommandValidator : AbstractValidator<CreateProductDegradeCommand>
{
    public CreateProductDegradeCommandValidator()
    {
        RuleFor(c => c.ProductDetailId).NotEmpty();
        RuleFor(c => c.Degrade).NotEmpty();
    }
}