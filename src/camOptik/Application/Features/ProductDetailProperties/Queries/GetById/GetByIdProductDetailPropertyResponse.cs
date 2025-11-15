using NArchitecture.Core.Application.Responses;
using Domain.Enums;

namespace Application.Features.ProductDetailProperties.Queries.GetById;

public class GetByIdProductDetailPropertyResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid ProductDetailId { get; set; }
    public string ProductName { get; set; }
    public string ProductCode { get; set; }
    public short BridgeWidth { get; set; }
    public short TempleLength { get; set; }
    public Measurement Measurement { get; set; }
    public double Star { get; set; }
    public bool Mirror { get; set; }
    public bool Polarize { get; set; }
    public bool UvProtection { get; set; }
}