using NArchitecture.Core.Application.Responses;

namespace Application.Features.Orders.Queries.GetById;

public class GetByIdOrderResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid CustomerAddressId { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal PaidPrice { get; set; }
}