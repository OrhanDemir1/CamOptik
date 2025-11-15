using NArchitecture.Core.Application.Responses;

namespace Application.Features.Currencies.Commands.Delete;

public class DeletedCurrencyResponse : IResponse
{
    public int Id { get; set; }
}