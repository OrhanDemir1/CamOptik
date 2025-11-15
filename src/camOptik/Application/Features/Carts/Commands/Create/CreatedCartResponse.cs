using NArchitecture.Core.Application.Responses;

namespace Application.Features.Carts.Commands.Create;

public class CreatedCartResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal PaidPrice { get; set; }
}