using NArchitecture.Core.Application.Responses;

namespace Application.Features.CartItems.Commands.Delete;

public class DeletedCartItemResponse : IResponse
{
    public Guid Id { get; set; }
}