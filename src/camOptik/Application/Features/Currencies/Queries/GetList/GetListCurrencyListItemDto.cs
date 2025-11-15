using NArchitecture.Core.Application.Dtos;

namespace Application.Features.Currencies.Queries.GetList;

public class GetListCurrencyListItemDto : IDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Symbol { get; set; }
}