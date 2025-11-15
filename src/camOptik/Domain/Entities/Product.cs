using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class Product : Entity<Guid>
{
    public Guid CategoryId { get; set; }
    public Guid BrandId { get; set; }
    public Guid AgeSegmentId { get; set; }
    public int GenderId { get; set; }
    public int CurrencyId { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }


    public virtual Category? Category { get; set; }
    public virtual Brand? Brand  { get; set; }
    public virtual AgeSegment? AgeSegment { get; set; }
    public virtual Gender? Gender { get; set; }
    public virtual Currency? Currency { get; set; }
    public virtual ProductDetail? ProductDetail { get; set; }

    public virtual ICollection<ProductImage> ProductImages { get; set; }
    public virtual ICollection<ProductUserInfo> ProductUserInfos { get; set; }
    public virtual ICollection<CartItem> CartItems { get; set; }
    public virtual ICollection<OrderItem> OrderItems { get; set; }

    

    public Product()
    {
        ProductImages = new HashSet<ProductImage>();
        ProductUserInfos = new HashSet<ProductUserInfo>();
        CartItems = new HashSet<CartItem>();
        OrderItems = new HashSet<OrderItem>();
    }

    public Product(
        Guid categoryId, Guid brandId, Guid ageSegmentId,
        int genderId, int currencyId, string name, decimal price) : this()
    {
        CategoryId = categoryId;
        BrandId = brandId;
        AgeSegmentId = ageSegmentId;
        GenderId = genderId;
        CurrencyId = currencyId;
        Name = name;
        Price = price;
    }
}
