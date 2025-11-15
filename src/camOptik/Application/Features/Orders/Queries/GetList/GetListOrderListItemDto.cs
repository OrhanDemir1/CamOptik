using NArchitecture.Core.Application.Dtos;

namespace Application.Features.Orders.Queries.GetList;

public class GetListOrderListItemDto : IDto
{
    public Guid Id { get; set; }
    public Guid CustomerAddressId { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal PaidPrice { get; set; }
}