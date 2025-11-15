using FluentValidation;

namespace Application.Features.FrameColors.Commands.Create;

public class CreateFrameColorCommandValidator : AbstractValidator<CreateFrameColorCommand>
{
    public CreateFrameColorCommandValidator()
    {
        RuleFor(c => c.ColorId).NotEmpty();
    }
}