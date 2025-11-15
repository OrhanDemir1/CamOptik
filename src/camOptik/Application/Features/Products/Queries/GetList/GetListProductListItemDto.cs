using NArchitecture.Core.Application.Dtos;

namespace Application.Features.Products.Queries.GetList;

public class GetListProductListItemDto : IDto
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }
    public Guid BrandId { get; set; }
    public Guid AgeSegmentId { get; set; }
    public int GenderId { get; set; }
    public int CurrencyId { get; set; }
    public string CategoryName { get; set; }
    public string BrandName { get; set; }
    public string AgeSegmentName { get; set; }
    public string GenderName { get; set; }
    public string CurrencyName { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
}