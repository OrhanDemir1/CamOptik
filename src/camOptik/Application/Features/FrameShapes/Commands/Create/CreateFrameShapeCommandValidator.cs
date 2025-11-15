using FluentValidation;

namespace Application.Features.FrameShapes.Commands.Create;

public class CreateFrameShapeCommandValidator : AbstractValidator<CreateFrameShapeCommand>
{
    public CreateFrameShapeCommandValidator()
    {
        RuleFor(c => c.Name).NotEmpty();
    }
}