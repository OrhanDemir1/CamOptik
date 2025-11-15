using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class AgeSegment : Entity<Guid>
{
    public string Name { get; set; }

    public virtual ICollection<Product> Products { get; set; }

    public AgeSegment()
    {
        Products = new HashSet<Product>();
    }

    public AgeSegment(string name) : this()
    {
        Name = name;
    }
}
