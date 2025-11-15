using FluentValidation;

namespace Application.Features.ProductDegrades.Commands.Delete;

public class DeleteProductDegradeCommandValidator : AbstractValidator<DeleteProductDegradeCommand>
{
    public DeleteProductDegradeCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}