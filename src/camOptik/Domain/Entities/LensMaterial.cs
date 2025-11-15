using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class LensMaterial : Entity<Guid>
{
    public Guid MaterialId { get; set; }

    public virtual Material? Material { get; set; }

    public virtual ICollection<LensInfo> LensInfos { get; set; }

    public LensMaterial()
    {
        LensInfos = new HashSet<LensInfo>();
    }

    public LensMaterial(Guid materialId) : this()
    {
        MaterialId = materialId;
    }
} 
