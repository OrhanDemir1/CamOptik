using NArchitecture.Core.Application.Responses;

namespace Application.Features.FrameMaterials.Commands.Update;

public class UpdatedFrameMaterialResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid MaterialId { get; set; }
}