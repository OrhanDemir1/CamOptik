using NArchitecture.Core.Application.Responses;

namespace Application.Features.ProductDegrades.Queries.GetById;

public class GetByIdProductDegradeResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid ProductDetailId { get; set; }
    public string ProductName { get; set; }
    public bool Degrade { get; set; }
}