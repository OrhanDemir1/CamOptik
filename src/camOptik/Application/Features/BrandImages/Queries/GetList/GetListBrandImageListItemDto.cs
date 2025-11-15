using NArchitecture.Core.Application.Dtos;

namespace Application.Features.BrandImages.Queries.GetList;

public class GetListBrandImageListItemDto : IDto
{
    public Guid Id { get; set; }
    public Guid BrandId { get; set; }
    public string BrandName { get; set; }
    public string ImagePath { get; set; }
}