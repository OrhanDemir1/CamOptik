using NArchitecture.Core.Application.Dtos;

namespace Application.Features.CartItems.Queries.GetList;

public class GetListCartItemListItemDto : IDto
{
    public Guid Id { get; set; }
    public Guid CartId { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; }
    public decimal ProductPrice { get; set; }
    public int Quantity { get; set; }
}