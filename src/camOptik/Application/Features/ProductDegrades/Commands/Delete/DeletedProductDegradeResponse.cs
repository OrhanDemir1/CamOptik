using NArchitecture.Core.Application.Responses;

namespace Application.Features.ProductDegrades.Commands.Delete;

public class DeletedProductDegradeResponse : IResponse
{
    public Guid Id { get; set; }
}