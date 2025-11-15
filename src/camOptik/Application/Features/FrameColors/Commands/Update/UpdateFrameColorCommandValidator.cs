using FluentValidation;

namespace Application.Features.FrameColors.Commands.Update;

public class UpdateFrameColorCommandValidator : AbstractValidator<UpdateFrameColorCommand>
{
    public UpdateFrameColorCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.ColorId).NotEmpty();
    }
}