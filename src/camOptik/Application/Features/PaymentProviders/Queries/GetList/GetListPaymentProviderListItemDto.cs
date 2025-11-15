using NArchitecture.Core.Application.Dtos;

namespace Application.Features.PaymentProviders.Queries.GetList;

public class GetListPaymentProviderListItemDto : IDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
}