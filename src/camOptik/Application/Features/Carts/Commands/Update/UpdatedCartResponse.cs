using NArchitecture.Core.Application.Responses;

namespace Application.Features.Carts.Commands.Update;

public class UpdatedCartResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal PaidPrice { get; set; }
}