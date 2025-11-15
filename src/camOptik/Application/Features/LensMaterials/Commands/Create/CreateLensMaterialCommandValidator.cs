using FluentValidation;

namespace Application.Features.LensMaterials.Commands.Create;

public class CreateLensMaterialCommandValidator : AbstractValidator<CreateLensMaterialCommand>
{
    public CreateLensMaterialCommandValidator()
    {
        RuleFor(c => c.MaterialId).NotEmpty();
    }
}