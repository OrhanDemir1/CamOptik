using FluentValidation;

namespace Application.Features.FrameShapes.Commands.Delete;

public class DeleteFrameShapeCommandValidator : AbstractValidator<DeleteFrameShapeCommand>
{
    public DeleteFrameShapeCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}