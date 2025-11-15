using NArchitecture.Core.Application.Responses;

namespace Application.Features.LensMaterials.Queries.GetById;

public class GetByIdLensMaterialResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid MaterialId { get; set; }
    public string MaterialName { get; set; }
}