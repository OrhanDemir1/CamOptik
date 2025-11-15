using FluentValidation;

namespace Application.Features.ProductDetails.Commands.Create;

public class CreateProductDetailCommandValidator : AbstractValidator<CreateProductDetailCommand>
{
    public CreateProductDetailCommandValidator()
    {
        RuleFor(c => c.ProductId).NotEmpty();
        RuleFor(c => c.ModelId).NotEmpty();
        RuleFor(c => c.ProductColorId).NotEmpty();
        RuleFor(c => c.LensInfoId).NotEmpty();
        RuleFor(c => c.FrameInfoId).NotEmpty();
        RuleFor(c => c.OriginId).NotEmpty();
    }
}