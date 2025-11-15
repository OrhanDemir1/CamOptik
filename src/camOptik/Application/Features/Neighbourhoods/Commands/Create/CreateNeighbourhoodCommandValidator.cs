using FluentValidation;

namespace Application.Features.Neighbourhoods.Commands.Create;

public class CreateNeighbourhoodCommandValidator : AbstractValidator<CreateNeighbourhoodCommand>
{
    public CreateNeighbourhoodCommandValidator()
    {
        RuleFor(c => c.CountyId).NotEmpty();
        RuleFor(c => c.Name).NotEmpty();
    }
}