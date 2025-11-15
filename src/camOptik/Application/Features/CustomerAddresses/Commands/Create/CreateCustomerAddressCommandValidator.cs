using FluentValidation;

namespace Application.Features.CustomerAddresses.Commands.Create;

public class CreateCustomerAddressCommandValidator : AbstractValidator<CreateCustomerAddressCommand>
{
    public CreateCustomerAddressCommandValidator()
    {
        RuleFor(c => c.CustomerId).NotEmpty();
        RuleFor(c => c.AddressId).NotEmpty();
        RuleFor(c => c.Title).NotEmpty();
        RuleFor(c => c.IsDefault).NotEmpty();
    }
}