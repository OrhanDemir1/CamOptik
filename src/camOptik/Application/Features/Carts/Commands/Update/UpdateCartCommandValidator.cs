using FluentValidation;

namespace Application.Features.Carts.Commands.Update;

public class UpdateCartCommandValidator : AbstractValidator<UpdateCartCommand>
{
    public UpdateCartCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.CustomerId).NotEmpty();
        RuleFor(c => c.TotalPrice).GreaterThanOrEqualTo(0);
        RuleFor(c => c.PaidPrice).GreaterThanOrEqualTo(0);
    }
}