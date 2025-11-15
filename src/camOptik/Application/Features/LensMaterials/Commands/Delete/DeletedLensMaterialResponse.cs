using NArchitecture.Core.Application.Responses;

namespace Application.Features.LensMaterials.Commands.Delete;

public class DeletedLensMaterialResponse : IResponse
{
    public Guid Id { get; set; }
}