using FluentValidation;

namespace Application.Features.AgeSegments.Commands.Delete;

public class DeleteAgeSegmentCommandValidator : AbstractValidator<DeleteAgeSegmentCommand>
{
    public DeleteAgeSegmentCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}