using NArchitecture.Core.Application.Responses;

namespace Application.Features.Currencies.Commands.Create;

public class CreatedCurrencyResponse : IResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Symbol { get; set; }
}