using NArchitecture.Core.Application.Responses;

namespace Application.Features.FrameColors.Commands.Create;

public class CreatedFrameColorResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid ColorId { get; set; }
}