using NArchitecture.Core.Application.Responses;

namespace Application.Features.Origins.Commands.Update;

public class UpdatedOriginResponse : IResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}