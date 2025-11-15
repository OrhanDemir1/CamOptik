using NArchitecture.Core.Application.Responses;

namespace Application.Features.ProductUserInfoes.Commands.Delete;

public class DeletedProductUserInfoResponse : IResponse
{
    public Guid Id { get; set; }
}