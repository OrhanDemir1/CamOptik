using NArchitecture.Core.Application.Responses;

namespace Application.Features.Payments.Queries.GetListInstallmentByCard;
public class GetListInstallmentByCardResponse : IResponse
{
    public string BankName { get; set; }
    public string CardFamilyName { get; set; }
    public string Status { get; set; }
    public List<GetInstallmentOption> Options { get; set; } = new();
}
