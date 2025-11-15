using FluentValidation;

namespace Application.Features.ProductDetails.Commands.Update;

public class UpdateProductDetailCommandValidator : AbstractValidator<UpdateProductDetailCommand>
{
    public UpdateProductDetailCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.ProductId).NotEmpty();
        RuleFor(c => c.ModelId).NotEmpty();
        RuleFor(c => c.ProductColorId).NotEmpty();
        RuleFor(c => c.LensInfoId).NotEmpty();
        RuleFor(c => c.FrameInfoId).NotEmpty();
        RuleFor(c => c.OriginId).NotEmpty();
    }
}