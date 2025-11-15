using NArchitecture.Core.Application.Dtos;

namespace Application.Features.AgeSegments.Queries.GetList;

public class GetListAgeSegmentListItemDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}