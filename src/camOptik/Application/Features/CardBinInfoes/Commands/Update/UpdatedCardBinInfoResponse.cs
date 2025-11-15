using NArchitecture.Core.Application.Responses;

namespace Application.Features.CardBinInfoes.Commands.Update;

public class UpdatedCardBinInfoResponse : IResponse
{
    public Guid Id { get; set; }
    public string BankName { get; set; }
    public string CardFamilyName { get; set; }
}