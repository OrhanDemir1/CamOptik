using FluentValidation;

namespace Application.Features.ProductDetailProperties.Commands.Delete;

public class DeleteProductDetailPropertyCommandValidator : AbstractValidator<DeleteProductDetailPropertyCommand>
{
    public DeleteProductDetailPropertyCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}