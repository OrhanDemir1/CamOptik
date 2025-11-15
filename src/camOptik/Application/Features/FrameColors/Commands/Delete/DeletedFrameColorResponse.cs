using NArchitecture.Core.Application.Responses;

namespace Application.Features.FrameColors.Commands.Delete;

public class DeletedFrameColorResponse : IResponse
{
    public Guid Id { get; set; }
}