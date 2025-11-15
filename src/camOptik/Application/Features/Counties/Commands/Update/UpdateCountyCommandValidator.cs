using FluentValidation;

namespace Application.Features.Counties.Commands.Update;

public class UpdateCountyCommandValidator : AbstractValidator<UpdateCountyCommand>
{
    public UpdateCountyCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.CityId).NotEmpty();
        RuleFor(c => c.Name).NotEmpty();
    }
}