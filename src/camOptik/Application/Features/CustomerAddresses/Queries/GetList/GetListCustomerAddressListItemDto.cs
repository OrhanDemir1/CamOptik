using NArchitecture.Core.Application.Dtos;

namespace Application.Features.CustomerAddresses.Queries.GetList;

public class GetListCustomerAddressListItemDto : IDto
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public Guid AddressId { get; set; }
    public string CustomerFirstName { get; set; }
    public string CustomerLastName { get; set; }
    public string Title { get; set; }
    public bool IsDefault { get; set; }
}