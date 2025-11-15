using FluentValidation;

namespace Application.Features.LensInfoes.Commands.Delete;

public class DeleteLensInfoCommandValidator : AbstractValidator<DeleteLensInfoCommand>
{
    public DeleteLensInfoCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}