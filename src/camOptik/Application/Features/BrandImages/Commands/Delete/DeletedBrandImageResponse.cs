using NArchitecture.Core.Application.Responses;

namespace Application.Features.BrandImages.Commands.Delete;

public class DeletedBrandImageResponse : IResponse
{
    public Guid Id { get; set; }
}