using NArchitecture.Core.Application.Responses;

namespace Application.Features.BrandImages.Queries.GetById;

public class GetByIdBrandImageResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid BrandId { get; set; }
    public string BrandName { get; set; }
    public string ImagePath { get; set; }
}