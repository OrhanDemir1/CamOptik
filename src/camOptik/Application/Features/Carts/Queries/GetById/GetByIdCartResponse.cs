using NArchitecture.Core.Application.Responses;

namespace Application.Features.Carts.Queries.GetById;

public class GetByIdCartResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerFirstName { get; set; }
    public string CustomerLastName { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal PaidPrice { get; set; }
}