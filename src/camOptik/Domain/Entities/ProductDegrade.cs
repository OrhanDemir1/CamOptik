using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class ProductDegrade : Entity<Guid>
{
    public Guid ProductDetailId { get; set; }
    public bool Degrade { get; set; }

    public virtual ProductDetail? ProductDetail { get; set; }

    public ProductDegrade()
    {
    }

    public ProductDegrade(Guid productDetailId, bool degrade) : this()
    {
        ProductDetailId = productDetailId;
        Degrade = degrade;
    }
}
