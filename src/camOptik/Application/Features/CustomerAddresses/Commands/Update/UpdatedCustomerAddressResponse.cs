using NArchitecture.Core.Application.Responses;

namespace Application.Features.CustomerAddresses.Commands.Update;

public class UpdatedCustomerAddressResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public Guid AddressId { get; set; }
    public string Title { get; set; }
    public bool IsDefault { get; set; }
}