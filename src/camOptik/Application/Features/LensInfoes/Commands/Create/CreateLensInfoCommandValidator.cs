using FluentValidation;

namespace Application.Features.LensInfoes.Commands.Create;

public class CreateLensInfoCommandValidator : AbstractValidator<CreateLensInfoCommand>
{
    public CreateLensInfoCommandValidator()
    {
        RuleFor(c => c.LensColorId).NotEmpty();
        RuleFor(c => c.LensMaterialId).NotEmpty();
        RuleFor(c => c.Size).NotEmpty();
        RuleFor(c => c.Measurement).NotEmpty();
    }
}