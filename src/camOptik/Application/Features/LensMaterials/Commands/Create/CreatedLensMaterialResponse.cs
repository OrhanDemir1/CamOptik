using NArchitecture.Core.Application.Responses;

namespace Application.Features.LensMaterials.Commands.Create;

public class CreatedLensMaterialResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid MaterialId { get; set; }
}