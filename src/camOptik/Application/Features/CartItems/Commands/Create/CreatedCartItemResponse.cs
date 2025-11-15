using NArchitecture.Core.Application.Responses;

namespace Application.Features.CartItems.Commands.Create;

public class CreatedCartItemResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid CartId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}