using FluentValidation;

namespace Application.Features.FrameInfoes.Commands.Update;

public class UpdateFrameInfoCommandValidator : AbstractValidator<UpdateFrameInfoCommand>
{
    public UpdateFrameInfoCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.FrameColorId).NotEmpty();
        RuleFor(c => c.FrameShapeId).NotEmpty();
        RuleFor(c => c.FrameMaterialId).NotEmpty();
    }
}