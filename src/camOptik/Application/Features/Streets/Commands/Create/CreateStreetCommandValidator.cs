using FluentValidation;

namespace Application.Features.Streets.Commands.Create;

public class CreateStreetCommandValidator : AbstractValidator<CreateStreetCommand>
{
    public CreateStreetCommandValidator()
    {
        RuleFor(c => c.NeighbourhoodId).NotEmpty();
        RuleFor(c => c.Name).NotEmpty();
    }
}