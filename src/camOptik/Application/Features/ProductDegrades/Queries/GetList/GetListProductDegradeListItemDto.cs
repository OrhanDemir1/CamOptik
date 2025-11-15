using NArchitecture.Core.Application.Dtos;

namespace Application.Features.ProductDegrades.Queries.GetList;

public class GetListProductDegradeListItemDto : IDto
{
    public Guid Id { get; set; }
    public Guid ProductDetailId { get; set; }
    public string ProductName { get; set; }
    public bool Degrade { get; set; }
}