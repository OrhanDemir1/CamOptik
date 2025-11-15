using NArchitecture.Core.Application.Responses;

namespace Application.Features.BrandImages.Commands.Create;

public class CreatedBrandImageResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid BrandId { get; set; }
    public string ImagePath { get; set; }
}