using FluentValidation;

namespace Application.Features.Orders.Commands.Update;

public class UpdateOrderCommandValidator : AbstractValidator<UpdateOrderCommand>
{
    public UpdateOrderCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.CustomerAddressId).NotEmpty();
        RuleFor(c => c.TotalPrice).GreaterThanOrEqualTo(0);
        RuleFor(c => c.PaidPrice).GreaterThanOrEqualTo(0);
    }
}