using NArchitecture.Core.Application.Dtos;

namespace Application.Features.Carts.Queries.GetList;

public class GetListCartListItemDto : IDto
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerFirstName { get; set; }
    public string CustomerLastName { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal PaidPrice { get; set; }
}