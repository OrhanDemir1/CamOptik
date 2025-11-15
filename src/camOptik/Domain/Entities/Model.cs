using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class Model : Entity<Guid>
{
    public string Number { get; set; }

    public virtual ICollection<ProductDetail> ProductDetails { get; set; }

    public Model()
    {
        ProductDetails = new HashSet<ProductDetail>();
    }

    public Model(string number) : this()
    {
        Number = number;
    }
}
