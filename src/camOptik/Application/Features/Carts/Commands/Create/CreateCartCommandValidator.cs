using FluentValidation;

namespace Application.Features.Carts.Commands.Create;

public class CreateCartCommandValidator : AbstractValidator<CreateCartCommand>
{
    public CreateCartCommandValidator()
    {
        RuleFor(c => c.CustomerId).NotEmpty();
        RuleFor(c => c.TotalPrice).GreaterThanOrEqualTo(0);
        RuleFor(c => c.PaidPrice).GreaterThanOrEqualTo(0);
    }
}