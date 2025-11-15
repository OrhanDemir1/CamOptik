using FluentValidation;

namespace Application.Features.AgeSegments.Commands.Create;

public class CreateAgeSegmentCommandValidator : AbstractValidator<CreateAgeSegmentCommand>
{
    public CreateAgeSegmentCommandValidator()
    {
        RuleFor(c => c.Name).NotEmpty();
    }
}