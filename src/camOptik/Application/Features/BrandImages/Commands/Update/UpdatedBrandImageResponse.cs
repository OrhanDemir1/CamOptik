using NArchitecture.Core.Application.Responses;

namespace Application.Features.BrandImages.Commands.Update;

public class UpdatedBrandImageResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid BrandId { get; set; }
    public string ImagePath { get; set; }
}