using NArchitecture.Core.Application.Responses;

namespace Application.Features.AgeSegments.Queries.GetById;

public class GetByIdAgeSegmentResponse : IResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}