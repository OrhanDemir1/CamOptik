using NArchitecture.Core.Application.Responses;

namespace Application.Features.Currencies.Queries.GetById;

public class GetByIdCurrencyResponse : IResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Symbol { get; set; }
}