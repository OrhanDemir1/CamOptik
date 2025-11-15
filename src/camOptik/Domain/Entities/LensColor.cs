using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class LensColor : Entity<Guid>
{
    public Guid ColorId { get; set; }

    public virtual Color? Color { get; set; }

    public virtual ICollection<LensInfo> LensInfos { get; set; }

    public LensColor()
    {
        LensInfos = new HashSet<LensInfo>();
    }

    public LensColor(Guid colorId) : this()
    {
        ColorId = colorId;
    }
}
