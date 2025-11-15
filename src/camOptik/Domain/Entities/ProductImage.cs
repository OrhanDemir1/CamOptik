using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class ProductImage : Entity<Guid>
{
    public Guid ProductId { get; set; }
    public string ImagePath { get; set; }

    public virtual Product? Product { get; set; }

    public ProductImage()
    {
    }

    public ProductImage(Guid productId, string imagePath) : this()
    {
        ProductId = productId;
        ImagePath = imagePath;
    }
}
