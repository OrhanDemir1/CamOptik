using FluentValidation;

namespace Application.Features.FrameMaterials.Commands.Create;

public class CreateFrameMaterialCommandValidator : AbstractValidator<CreateFrameMaterialCommand>
{
    public CreateFrameMaterialCommandValidator()
    {
        RuleFor(c => c.MaterialId).NotEmpty();
    }
}