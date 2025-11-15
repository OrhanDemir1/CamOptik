using FluentValidation;

namespace Application.Features.AgeSegments.Commands.Update;

public class UpdateAgeSegmentCommandValidator : AbstractValidator<UpdateAgeSegmentCommand>
{
    public UpdateAgeSegmentCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.Name).NotEmpty();
    }
}