using NArchitecture.Core.Application.Responses;

namespace Application.Features.CardBinInfoes.Commands.Create;

public class CreatedCardBinInfoResponse : IResponse
{
    public Guid Id { get; set; }
    public string BankName { get; set; }
    public string CardFamilyName { get; set; }
}