using NArchitecture.Core.Application.Responses;

namespace Application.Features.AgeSegments.Commands.Update;

public class UpdatedAgeSegmentResponse : IResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}