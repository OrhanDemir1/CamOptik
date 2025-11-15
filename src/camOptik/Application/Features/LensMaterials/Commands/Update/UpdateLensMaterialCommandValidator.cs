using FluentValidation;

namespace Application.Features.LensMaterials.Commands.Update;

public class UpdateLensMaterialCommandValidator : AbstractValidator<UpdateLensMaterialCommand>
{
    public UpdateLensMaterialCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.MaterialId).NotEmpty();
    }
}