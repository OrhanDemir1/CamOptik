using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class ProductColor : Entity<Guid>
{
    public Guid ColorId { get; set; }

    public virtual Color? Color { get; set; }

    public virtual ICollection<ProductDetail> ProductDetails { get; set; }

    public ProductColor()
    {
        ProductDetails = new HashSet<ProductDetail>();
    }

    public ProductColor(Guid colorId) : this()
    {
        ColorId = colorId;
    }
}
