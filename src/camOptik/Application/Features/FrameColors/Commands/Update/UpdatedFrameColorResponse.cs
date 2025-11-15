using NArchitecture.Core.Application.Responses;

namespace Application.Features.FrameColors.Commands.Update;

public class UpdatedFrameColorResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid ColorId { get; set; }
}