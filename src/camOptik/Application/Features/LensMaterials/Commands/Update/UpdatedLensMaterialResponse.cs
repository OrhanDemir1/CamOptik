using NArchitecture.Core.Application.Responses;

namespace Application.Features.LensMaterials.Commands.Update;

public class UpdatedLensMaterialResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid MaterialId { get; set; }
}