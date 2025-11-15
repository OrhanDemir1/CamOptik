using FluentValidation;

namespace Application.Features.Origins.Commands.Create;

public class CreateOriginCommandValidator : AbstractValidator<CreateOriginCommand>
{
    public CreateOriginCommandValidator()
    {
        RuleFor(c => c.Name).NotEmpty();
    }
}