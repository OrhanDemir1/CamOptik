using NArchitecture.Core.Application.Responses;

namespace Application.Features.LensColors.Queries.GetById;

public class GetByIdLensColorResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid ColorId { get; set; }
    public string ColorName { get; set; }
}