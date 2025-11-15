using FluentValidation;

namespace Application.Features.BrandImages.Commands.Create;

public class CreateBrandImageCommandValidator : AbstractValidator<CreateBrandImageCommand>
{
    public CreateBrandImageCommandValidator()
    {
        RuleFor(c => c.BrandId).NotEmpty();
        RuleFor(c => c.ImagePath).NotEmpty();
    }
}