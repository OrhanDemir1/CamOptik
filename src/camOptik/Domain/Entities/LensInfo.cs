using Domain.Enums;
using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class LensInfo : Entity<Guid>
{
    public Guid LensColorId { get; set; }
    public Guid LensMaterialId { get; set; }
    public short Size { get; set; }
    public Measurement Measurement { get; set; }

    public virtual LensColor? LensColor { get; set; }
    public virtual LensMaterial? LensMaterial { get; set; }

    public virtual ICollection<ProductDetail> ProductDetails { get; set; }

    public LensInfo()
    {
        ProductDetails = new HashSet<ProductDetail>();
        Measurement = Measurement.Mm;
    }

    public LensInfo(Guid lensColorId, Guid lensMaterialId, short size) : this()
    { 
        LensColorId = lensColorId;
        LensMaterialId = lensMaterialId;
        Size = size;
    }
}
