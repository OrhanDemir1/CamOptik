using NArchitecture.Core.Application.Responses;

namespace Application.Features.Products.Commands.Update;

public class UpdatedProductResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }
    public Guid BrandId { get; set; }
    public Guid AgeSegmentId { get; set; }
    public int GenderId { get; set; }
    public int CurrencyId { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
}