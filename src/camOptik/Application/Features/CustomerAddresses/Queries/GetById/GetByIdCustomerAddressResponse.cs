using NArchitecture.Core.Application.Responses;

namespace Application.Features.CustomerAddresses.Queries.GetById;

public class GetByIdCustomerAddressResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public Guid AddressId { get; set; }
    public string CustomerFirstName { get; set; }
    public string CustomerLastName { get; set; }
    public string Title { get; set; }
    public bool IsDefault { get; set; }
}