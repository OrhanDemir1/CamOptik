using NArchitecture.Core.Application.Responses;

namespace Application.Features.CustomerAddresses.Commands.Delete;

public class DeletedCustomerAddressResponse : IResponse
{
    public Guid Id { get; set; }
}