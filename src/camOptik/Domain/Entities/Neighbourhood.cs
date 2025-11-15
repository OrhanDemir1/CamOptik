using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class Neighbourhood : Entity<Guid>
{
    public Guid CountyId { get; set; }
    public string Name { get; set; }

    public virtual County? County { get; set; }

    public virtual ICollection<Street> Streets { get; set; }

    public Neighbourhood()
    {
        Name = string.Empty;
        Streets = new HashSet<Street>();
    }

    public Neighbourhood(Guid countyId, string name) : this()
    {
        CountyId = countyId;
        Name = name;
    }
}