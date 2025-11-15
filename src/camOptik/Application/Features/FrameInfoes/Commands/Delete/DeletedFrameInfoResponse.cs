using NArchitecture.Core.Application.Responses;

namespace Application.Features.FrameInfoes.Commands.Delete;

public class DeletedFrameInfoResponse : IResponse
{
    public Guid Id { get; set; }
}