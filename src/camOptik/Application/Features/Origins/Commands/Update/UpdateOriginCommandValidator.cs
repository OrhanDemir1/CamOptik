using FluentValidation;

namespace Application.Features.Origins.Commands.Update;

public class UpdateOriginCommandValidator : AbstractValidator<UpdateOriginCommand>
{
    public UpdateOriginCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.Name).NotEmpty();
    }
}