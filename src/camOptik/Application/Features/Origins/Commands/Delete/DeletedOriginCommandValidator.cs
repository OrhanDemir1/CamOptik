using FluentValidation;

namespace Application.Features.Origins.Commands.Delete;

public class DeleteOriginCommandValidator : AbstractValidator<DeleteOriginCommand>
{
    public DeleteOriginCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}