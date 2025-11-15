using FluentValidation;

namespace Application.Features.Orders.Commands.Create;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(c => c.CustomerAddressId).NotEmpty();
        RuleFor(c => c.TotalPrice).GreaterThanOrEqualTo(0);
        RuleFor(c => c.PaidPrice).GreaterThanOrEqualTo(0);
    }
}