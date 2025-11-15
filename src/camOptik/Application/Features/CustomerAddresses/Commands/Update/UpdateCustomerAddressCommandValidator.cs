using FluentValidation;

namespace Application.Features.CustomerAddresses.Commands.Update;

public class UpdateCustomerAddressCommandValidator : AbstractValidator<UpdateCustomerAddressCommand>
{
    public UpdateCustomerAddressCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.CustomerId).NotEmpty();
        RuleFor(c => c.AddressId).NotEmpty();
        RuleFor(c => c.Title).NotEmpty();
        RuleFor(c => c.IsDefault).NotEmpty();
    }
}