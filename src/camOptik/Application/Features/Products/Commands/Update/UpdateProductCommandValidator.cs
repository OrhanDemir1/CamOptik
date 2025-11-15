using FluentValidation;

namespace Application.Features.Products.Commands.Update;

public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.CategoryId).NotEmpty();
        RuleFor(c => c.BrandId).NotEmpty();
        RuleFor(c => c.AgeSegmentId).NotEmpty();
        RuleFor(c => c.GenderId).NotEmpty();
        RuleFor(c => c.CurrencyId).NotEmpty();
        RuleFor(c => c.Name).NotEmpty();
        RuleFor(c => c.Price).NotEmpty();
    }
}