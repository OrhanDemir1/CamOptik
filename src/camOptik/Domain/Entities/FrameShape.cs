using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class FrameShape : Entity<Guid>
{
    public string Name { get; set; }

    public virtual ICollection<FrameInfo> FrameInfos { get; set; }

    public FrameShape()
    {
        FrameInfos = new HashSet<FrameInfo>();
    }

    public FrameShape(string name) : this()
    {
        Name = name;
    }
}
