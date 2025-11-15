using NArchitecture.Core.Application.Responses;

namespace Application.Features.Origins.Queries.GetById;

public class GetByIdOriginResponse : IResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}