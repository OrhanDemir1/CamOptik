using NArchitecture.Core.Application.Responses;

namespace Application.Features.ProductDegrades.Commands.Create;

public class CreatedProductDegradeResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid ProductDetailId { get; set; }
    public bool Degrade { get; set; }
}