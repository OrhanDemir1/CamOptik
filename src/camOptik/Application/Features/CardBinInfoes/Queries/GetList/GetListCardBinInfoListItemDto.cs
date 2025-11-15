using NArchitecture.Core.Application.Dtos;

namespace Application.Features.CardBinInfoes.Queries.GetList;

public class GetListCardBinInfoListItemDto : IDto
{
    public Guid Id { get; set; }
    public string BankName { get; set; }
    public string CardFamilyName { get; set; }
}