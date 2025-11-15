using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class FrameColor : Entity<Guid>
{
    public Guid ColorId { get; set; }

    public virtual Color? Color { get; set; }

    public virtual ICollection<FrameInfo> FrameInfos { get; set; }

    public FrameColor()
    {
        FrameInfos = new HashSet<FrameInfo>();
    }

    public FrameColor(Guid colorId) : this()
    {
        ColorId = colorId;
    }
}
