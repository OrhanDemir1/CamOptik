using FluentValidation;

namespace Application.Features.ProductDegrades.Commands.Update;

public class UpdateProductDegradeCommandValidator : AbstractValidator<UpdateProductDegradeCommand>
{
    public UpdateProductDegradeCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.ProductDetailId).NotEmpty();
        RuleFor(c => c.Degrade).NotEmpty();
    }
}