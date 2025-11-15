using NArchitecture.Core.Application.Responses;

namespace Application.Features.ProductDetailProperties.Commands.Delete;

public class DeletedProductDetailPropertyResponse : IResponse
{
    public Guid Id { get; set; }
}