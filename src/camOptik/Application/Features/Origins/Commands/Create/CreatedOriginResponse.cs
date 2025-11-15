using NArchitecture.Core.Application.Responses;

namespace Application.Features.Origins.Commands.Create;

public class CreatedOriginResponse : IResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}