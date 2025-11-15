using Domain.Enums;
using NArchitecture.Core.Application.Responses;

namespace Application.Features.ProductDetails.Queries.GetById;
public class GetByIdProductDetailResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Guid ModelId { get; set; }
    public Guid ProductColorId { get; set; }
    public Guid LensInfoId { get; set; }
    public Guid FrameInfoId { get; set; }
    public Guid OriginId { get; set; }
    public string ProductName { get; set; }
    public string ModelNumber { get; set; }
    public string ProductColorName { get; set; }
    public string LensInfoColorName { get; set; }
    public string LensInfoMaterialName { get; set; }
    public string LensInfoSize { get; set; }
    public Measurement LensInfoMeasurement { get; set; }
    public string FrameInfoColorName { get; set; }
    public string FrameInfoShapeName { get; set; }
    public string FrameInfoMaterialName { get; set; }
    public string OriginName { get; set; }

}