using FluentValidation;

namespace Application.Features.LensColors.Commands.Create;

public class CreateLensColorCommandValidator : AbstractValidator<CreateLensColorCommand>
{
    public CreateLensColorCommandValidator()
    {
        RuleFor(c => c.ColorId).NotEmpty();
    }
}