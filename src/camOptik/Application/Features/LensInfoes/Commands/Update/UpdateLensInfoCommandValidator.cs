using FluentValidation;

namespace Application.Features.LensInfoes.Commands.Update;

public class UpdateLensInfoCommandValidator : AbstractValidator<UpdateLensInfoCommand>
{
    public UpdateLensInfoCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.LensColorId).NotEmpty();
        RuleFor(c => c.LensMaterialId).NotEmpty();
        RuleFor(c => c.Size).NotEmpty();
        RuleFor(c => c.Measurement).NotEmpty();
    }
}