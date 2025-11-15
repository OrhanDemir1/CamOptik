using FluentValidation;

namespace Application.Features.LensColors.Commands.Update;

public class UpdateLensColorCommandValidator : AbstractValidator<UpdateLensColorCommand>
{
    public UpdateLensColorCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.ColorId).NotEmpty();
    }
}