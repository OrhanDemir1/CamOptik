using FluentValidation;

namespace Application.Features.FrameInfoes.Commands.Delete;

public class DeleteFrameInfoCommandValidator : AbstractValidator<DeleteFrameInfoCommand>
{
    public DeleteFrameInfoCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}