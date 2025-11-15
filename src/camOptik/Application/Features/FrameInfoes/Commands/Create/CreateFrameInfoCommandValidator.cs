using FluentValidation;

namespace Application.Features.FrameInfoes.Commands.Create;

public class CreateFrameInfoCommandValidator : AbstractValidator<CreateFrameInfoCommand>
{
    public CreateFrameInfoCommandValidator()
    {
        RuleFor(c => c.FrameColorId).NotEmpty();
        RuleFor(c => c.FrameShapeId).NotEmpty();
        RuleFor(c => c.FrameMaterialId).NotEmpty();
    }
}