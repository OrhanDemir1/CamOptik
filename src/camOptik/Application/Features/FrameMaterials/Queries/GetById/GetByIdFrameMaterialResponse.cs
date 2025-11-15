using NArchitecture.Core.Application.Responses;

namespace Application.Features.FrameMaterials.Queries.GetById;

public class GetByIdFrameMaterialResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid MaterialId { get; set; }
    public string MaterialName { get; set; }
}