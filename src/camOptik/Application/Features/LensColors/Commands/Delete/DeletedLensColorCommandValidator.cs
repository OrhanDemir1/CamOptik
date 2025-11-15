using FluentValidation;

namespace Application.Features.LensColors.Commands.Delete;

public class DeleteLensColorCommandValidator : AbstractValidator<DeleteLensColorCommand>
{
    public DeleteLensColorCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}