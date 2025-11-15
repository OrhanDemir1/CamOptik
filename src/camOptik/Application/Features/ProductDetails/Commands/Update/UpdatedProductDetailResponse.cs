using NArchitecture.Core.Application.Responses;

namespace Application.Features.ProductDetails.Commands.Update;

public class UpdatedProductDetailResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Guid ModelId { get; set; }
    public Guid ProductColorId { get; set; }
    public Guid LensInfoId { get; set; }
    public Guid FrameInfoId { get; set; }
    public Guid OriginId { get; set; }
}