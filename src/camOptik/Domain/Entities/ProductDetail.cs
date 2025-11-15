using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class ProductDetail : Entity<Guid>
{
    public Guid ProductId { get; set; }
    public Guid ModelId { get; set; }
    public Guid ProductColorId { get; set; }
    public Guid LensInfoId { get; set; }
    public Guid FrameInfoId { get; set; }
    public Guid OriginId { get; set; }


    public virtual Product? Product { get; set; }
    public virtual Model? Model { get; set; }
    public virtual ProductColor? ProductColor { get; set; }
    public virtual LensInfo? LensInfo { get; set; }
    public virtual FrameInfo? FrameInfo { get; set; }
    public virtual Origin? Origin { get; set; }
    public virtual ProductDetailProperty? ProductDetailProperty { get; set; }

    public virtual ICollection<ProductDegrade> ProductDegrades { get; set; }


    public ProductDetail()
    {
        ProductDegrades = new HashSet<ProductDegrade>();
    }

    public ProductDetail(
        Guid productId, Guid modelId, Guid productColorId, Guid lensInfoId,
        Guid frameInfoId, Guid originId) : this()
    {
        ProductId = productId;
        ModelId = modelId;
        ProductColorId = productColorId;
        LensInfoId = lensInfoId;
        FrameInfoId = frameInfoId;
        OriginId = originId;
    }
}
