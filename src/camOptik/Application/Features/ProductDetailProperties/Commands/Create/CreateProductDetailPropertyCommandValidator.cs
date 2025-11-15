using FluentValidation;

namespace Application.Features.ProductDetailProperties.Commands.Create;

public class CreateProductDetailPropertyCommandValidator : AbstractValidator<CreateProductDetailPropertyCommand>
{
    public CreateProductDetailPropertyCommandValidator()
    {
        RuleFor(c => c.ProductDetailId).NotEmpty();
        RuleFor(c => c.ProductCode).NotEmpty();
        RuleFor(c => c.BridgeWidth).NotEmpty();
        RuleFor(c => c.TempleLength).NotEmpty();
        RuleFor(c => c.Measurement).NotEmpty();
        RuleFor(c => c.Star).NotEmpty();
        RuleFor(c => c.Mirror).NotEmpty();
        RuleFor(c => c.Polarize).NotEmpty();
        RuleFor(c => c.UvProtection).NotEmpty();
    }
}