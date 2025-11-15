using NArchitecture.Core.Application.Responses;

namespace Application.Features.CartItems.Queries.GetById;

public class GetByIdCartItemResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid CartId { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; }
    public decimal ProductPrice { get; set; }
    public int Quantity { get; set; }
}