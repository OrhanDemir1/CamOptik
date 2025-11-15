using NArchitecture.Core.Application.Responses;

namespace Application.Features.CardBinInfoes.Commands.Delete;

public class DeletedCardBinInfoResponse : IResponse
{
    public Guid Id { get; set; }
}