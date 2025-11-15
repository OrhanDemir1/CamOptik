using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class Street : Entity<Guid>
{
    public Guid NeighbourhoodId { get; set; }
    public string Name { get; set; }

    public virtual Neighbourhood? Neighbourhood { get; set; }

    public virtual ICollection<Address> Addresses { get; set; }

    public Street()
    {
        Name = string.Empty;
        Addresses = new HashSet<Address>();
    }

    public Street(Guid neighbourhoodId, string name) : this()
    {
        NeighbourhoodId = neighbourhoodId;
        Name = name;
    }
}