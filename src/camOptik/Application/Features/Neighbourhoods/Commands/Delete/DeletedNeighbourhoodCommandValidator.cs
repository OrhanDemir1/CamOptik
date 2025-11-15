using FluentValidation;

namespace Application.Features.Neighbourhoods.Commands.Delete;

public class DeleteNeighbourhoodCommandValidator : AbstractValidator<DeleteNeighbourhoodCommand>
{
    public DeleteNeighbourhoodCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}