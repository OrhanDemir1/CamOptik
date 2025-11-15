using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class FrameMaterial : Entity<Guid>
{
    public Guid MaterialId { get; set; }

    public virtual Material? Material { get; set; }

    public virtual ICollection<FrameInfo> FrameInfos { get; set; }

    public FrameMaterial()
    {
        FrameInfos = new HashSet<FrameInfo>();
    }

    public FrameMaterial(Guid materialId) : this()
    {
        MaterialId = materialId;
    }
}
