using NArchitecture.Core.Application.Responses;

namespace Application.Features.FrameMaterials.Commands.Create;

public class CreatedFrameMaterialResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid MaterialId { get; set; }
}