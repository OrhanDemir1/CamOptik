using FluentValidation;

namespace Application.Features.Counties.Commands.Delete;

public class DeleteCountyCommandValidator : AbstractValidator<DeleteCountyCommand>
{
    public DeleteCountyCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}