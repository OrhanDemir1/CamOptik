using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class Color : Entity<Guid>
{
    public string Name { get; set; }

    public virtual ICollection<FrameColor> FrameColors { get; set; }
    public virtual ICollection<ProductColor> ProductColors { get; set; }
    public virtual ICollection<LensColor> LensColors { get; set; }

    public Color()
    {
        FrameColors = new HashSet<FrameColor>();
        ProductColors = new HashSet<ProductColor>();
        LensColors = new HashSet<LensColor>();
    }

    public Color(string name) : this()
    {
        Name = name;
    }
}
