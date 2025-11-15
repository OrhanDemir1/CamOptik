using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class County : Entity<Guid>
{
    public Guid CityId { get; set; }
    public string Name { get; set; }

    public virtual City? City { get; set; }

    public virtual ICollection<Neighbourhood> Neighbourhoods { get; set; }

    public County()
    {
        Name = string.Empty;
        Neighbourhoods = new HashSet<Neighbourhood>();
    }

    public County(Guid cityId, string name) : this()
    {
        CityId = cityId;
        Name = name;
    }
}