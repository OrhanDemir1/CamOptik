using NArchitecture.Core.Application.Responses;

namespace Application.Features.Carts.Commands.Delete;

public class DeletedCartResponse : IResponse
{
    public Guid Id { get; set; }
}