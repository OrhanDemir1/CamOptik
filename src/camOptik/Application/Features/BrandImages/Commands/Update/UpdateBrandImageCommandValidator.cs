using FluentValidation;

namespace Application.Features.BrandImages.Commands.Update;

public class UpdateBrandImageCommandValidator : AbstractValidator<UpdateBrandImageCommand>
{
    public UpdateBrandImageCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.BrandId).NotEmpty();
        RuleFor(c => c.ImagePath).NotEmpty();
    }
}