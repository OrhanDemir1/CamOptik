using FluentValidation;

namespace Application.Features.FrameShapes.Commands.Update;

public class UpdateFrameShapeCommandValidator : AbstractValidator<UpdateFrameShapeCommand>
{
    public UpdateFrameShapeCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.Name).NotEmpty();
    }
}