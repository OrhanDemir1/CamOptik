using NArchitecture.Core.Application.Dtos;

namespace Application.Features.LensMaterials.Queries.GetList;

public class GetListLensMaterialListItemDto : IDto
{
    public Guid Id { get; set; }
    public Guid MaterialId { get; set; }
    public string MaterialName { get; set; }
}