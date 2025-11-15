using FluentValidation;

namespace Application.Features.BrandImages.Commands.Delete;

public class DeleteBrandImageCommandValidator : AbstractValidator<DeleteBrandImageCommand>
{
    public DeleteBrandImageCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}