using FluentValidation;

namespace Application.Features.Counties.Commands.Create;

public class CreateCountyCommandValidator : AbstractValidator<CreateCountyCommand>
{
    public CreateCountyCommandValidator()
    {
        RuleFor(c => c.CityId).NotEmpty();
        RuleFor(c => c.Name).NotEmpty();
    }
}