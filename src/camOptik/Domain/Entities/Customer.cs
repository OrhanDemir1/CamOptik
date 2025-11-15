using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;

public class Customer : Entity<Guid>
{
    public Guid UserId { get; set; }
    public int GenderId { get; set; }

    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string PhoneNumber { get; set; }

    public virtual User? User { get; set; }
    public virtual Gender? Gender { get; set; }

    public virtual ICollection<CustomerAddress> CustomerAddresses { get; set; }
    public virtual ICollection<Cart> Carts { get; set; }

    public Customer()
    {
        FirstName = string.Empty;
        LastName = string.Empty;
        CustomerAddresses = new HashSet<CustomerAddress>();
        Carts = new HashSet<Cart>();
    }

    public Customer(Guid userId, int genderId, string firstName, string lastName,
                    DateTime? dateOfBirth, string phoneNumber) : this()
    {
        UserId = userId;
        GenderId = genderId;
        FirstName = firstName;
        LastName = lastName;
        DateOfBirth = dateOfBirth;
        PhoneNumber = phoneNumber;
    }
}
