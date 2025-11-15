using NArchitecture.Core.Application.Responses;

namespace Application.Features.ProductColors.Queries.GetById;

public class GetByIdProductColorResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid ColorId { get; set; }
    public string ColorName { get; set; }
}