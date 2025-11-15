using FluentValidation;

namespace Application.Features.FrameColors.Commands.Delete;

public class DeleteFrameColorCommandValidator : AbstractValidator<DeleteFrameColorCommand>
{
    public DeleteFrameColorCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}