using FluentValidation;

namespace Application.Features.FrameMaterials.Commands.Update;

public class UpdateFrameMaterialCommandValidator : AbstractValidator<UpdateFrameMaterialCommand>
{
    public UpdateFrameMaterialCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.MaterialId).NotEmpty();
    }
}