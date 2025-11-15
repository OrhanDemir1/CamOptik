using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class CustomerAddress : Entity<Guid>
{
    public Guid CustomerId { get; set; }
    public Guid AddressId { get; set; }
    public string Title { get; set; } // Ev, İş, vb.
    public bool IsDefault { get; set; }

    public virtual Customer? Customer { get; set; }
    public virtual Address? Address { get; set; }

    public virtual ICollection<Order> Orders { get; set; }

    public CustomerAddress()
    {
        Title = string.Empty;
        IsDefault = false;
        Orders = new HashSet<Order>();
    }

    public CustomerAddress(Guid customerId, Guid addressId, string title, bool isDefault) : this()
    {
        CustomerId = customerId;
        AddressId = addressId;
        Title = title;
        IsDefault = isDefault;
    }
}