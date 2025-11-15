using NArchitecture.Core.Application.Responses;

namespace Application.Features.Origins.Commands.Delete;

public class DeletedOriginResponse : IResponse
{
    public Guid Id { get; set; }
}