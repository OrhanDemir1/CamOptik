using NArchitecture.Core.Application.Responses;

namespace Application.Features.CardBinInfoes.Queries.GetById;

public class GetByIdCardBinInfoResponse : IResponse
{
    public Guid Id { get; set; }
    public string BankName { get; set; }
    public string CardFamilyName { get; set; }
}