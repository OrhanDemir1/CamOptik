using NArchitecture.Core.Application.Responses;

namespace Application.Features.AgeSegments.Commands.Delete;

public class DeletedAgeSegmentResponse : IResponse
{
    public Guid Id { get; set; }
}