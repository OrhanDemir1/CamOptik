using NArchitecture.Core.Application.Responses;

namespace Application.Features.FrameMaterials.Commands.Delete;

public class DeletedFrameMaterialResponse : IResponse
{
    public Guid Id { get; set; }
}