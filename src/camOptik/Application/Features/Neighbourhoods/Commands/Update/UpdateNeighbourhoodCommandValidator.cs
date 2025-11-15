using FluentValidation;

namespace Application.Features.Neighbourhoods.Commands.Update;

public class UpdateNeighbourhoodCommandValidator : AbstractValidator<UpdateNeighbourhoodCommand>
{
    public UpdateNeighbourhoodCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.CountyId).NotEmpty();
        RuleFor(c => c.Name).NotEmpty();
    }
}