using Domain.Enums;
using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class ProductDetailProperty : Entity<Guid>
{
    public Guid ProductDetailId { get; set; }
    public string ProductCode { get; set; }
    public short BridgeWidth { get; set; } // köprü uzunluğu
    public short TempleLength { get; set; } // sap uzunluğu
    public Measurement Measurement { get; set; }
    public double Star { get; set; }
    public bool Mirror { get; set; } // Ayna = yok
    public bool Polarize { get; set; } // Ayna = yok
    public bool UvProtection { get; set; }

    public virtual ProductDetail? ProductDetail { get; set; }

    public ProductDetailProperty()
    {
    }

    public ProductDetailProperty(
        Guid productDetailId, string productCode, short bridgeWidth,
        short templeLength, Measurement measurement, double star,
        bool mirror, bool polarize, bool uvProtection) : this()
    {
        ProductDetailId = productDetailId;
        ProductCode = productCode;
        BridgeWidth = bridgeWidth;
        TempleLength = templeLength;
        Measurement = measurement;
        Star = star;
        Mirror = mirror;
        Polarize = polarize;
        UvProtection = uvProtection;
    }
}
