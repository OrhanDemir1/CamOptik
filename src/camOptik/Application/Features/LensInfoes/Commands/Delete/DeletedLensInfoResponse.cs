using NArchitecture.Core.Application.Responses;

namespace Application.Features.LensInfoes.Commands.Delete;

public class DeletedLensInfoResponse : IResponse
{
    public Guid Id { get; set; }
}