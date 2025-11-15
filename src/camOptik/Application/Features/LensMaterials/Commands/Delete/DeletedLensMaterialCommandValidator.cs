using FluentValidation;

namespace Application.Features.LensMaterials.Commands.Delete;

public class DeleteLensMaterialCommandValidator : AbstractValidator<DeleteLensMaterialCommand>
{
    public DeleteLensMaterialCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}