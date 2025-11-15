using FluentValidation;

namespace Application.Features.FrameMaterials.Commands.Delete;

public class DeleteFrameMaterialCommandValidator : AbstractValidator<DeleteFrameMaterialCommand>
{
    public DeleteFrameMaterialCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}