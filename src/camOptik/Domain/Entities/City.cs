using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class City : Entity<Guid>
{
    public string Name { get; set; }
    public string? Code { get; set; }

    public virtual ICollection<County> Counties { get; set; }

    public City()
    {
        Name = string.Empty;
        Counties = new HashSet<County>();
    }

    public City(string name, string? code = null) : this()
    {
        Name = name;
        Code = code;
    }
}