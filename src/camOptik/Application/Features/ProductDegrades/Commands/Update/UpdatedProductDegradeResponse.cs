using NArchitecture.Core.Application.Responses;

namespace Application.Features.ProductDegrades.Commands.Update;

public class UpdatedProductDegradeResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid ProductDetailId { get; set; }
    public bool Degrade { get; set; }
}