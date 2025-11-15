using NArchitecture.Core.Application.Dtos;

namespace Application.Features.FrameMaterials.Queries.GetList;

public class GetListFrameMaterialListItemDto : IDto
{
    public Guid Id { get; set; }
    public Guid MaterialId { get; set; }
    public string MaterialName { get; set; }
}