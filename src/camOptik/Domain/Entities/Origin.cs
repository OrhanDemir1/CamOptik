using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class Origin : Entity<Guid>
{
    public string Name { get; set; }

    public virtual ICollection<ProductDetail> ProductDetails { get; set; }

    public Origin()
    {
        ProductDetails = new HashSet<ProductDetail>();
    }

    public Origin(string name) : this()
    {
        Name = name;
    }
}
