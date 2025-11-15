using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class FrameInfo : Entity<Guid>
{
    public Guid FrameColorId { get; set; }
    public Guid FrameShapeId { get; set; }
    public Guid FrameMaterialId { get; set; }

    public virtual FrameColor? FrameColor { get; set; }
    public virtual FrameShape? FrameShape { get; set; }
    public virtual FrameMaterial? FrameMaterial { get; set; }

    public virtual ICollection<ProductDetail> ProductDetails { get; set; }

    public FrameInfo()
    {
        ProductDetails = new HashSet<ProductDetail>();
    }

    public FrameInfo(Guid frameColorId, Guid frameShapeId, Guid frameMaterialId) : this()
    {
        FrameColorId = frameColorId;
        FrameShapeId = frameShapeId;
        FrameMaterialId = frameMaterialId;
    }
}
