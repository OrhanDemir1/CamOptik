using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class Brand : Entity<Guid>
{
    public string Name { get; set; }

    public virtual ICollection<Product> Products { get; set; }
    public virtual ICollection<BrandImage> BrandImages { get; set; }

    public Brand()
    {
        Products = new HashSet<Product>();
        BrandImages = new HashSet<BrandImage>();
    }

    public Brand(string name) : this()
    {
        Name = name;
    }
}
