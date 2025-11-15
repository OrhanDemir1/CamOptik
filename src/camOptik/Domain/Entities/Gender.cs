using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class Gender : Entity<int>
{
    public string Name { get; set; }

    public virtual ICollection<Product> Products { get; set; }
    public virtual ICollection<Customer> Customers { get; set; }

    public Gender()
    {
        Products = new HashSet<Product>();
        Customers = new HashSet<Customer>();
    }

    public Gender(string name) : this()
    {
        Name = name;
    }
}
