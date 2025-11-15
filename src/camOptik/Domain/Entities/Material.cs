using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class Material : Entity<Guid>
{
    public string Name { get; set; }

    public virtual ICollection<FrameMaterial> FrameMaterials { get; set; }
    public virtual ICollection<LensMaterial> LensMaterials { get; set; }

    public Material()
    {
        FrameMaterials = new HashSet<FrameMaterial>();
        LensMaterials = new HashSet<LensMaterial>();
    }

    public Material(string name) : this()
    {
        Name = name;
    }
}
