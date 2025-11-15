using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class Currency : Entity<int>
{
    public string Name { get; set; }
    public string Symbol { get; set; }

    public virtual ICollection<Product> Products { get; set; }
    public virtual ICollection<PaymentLog> PaymentLogs { get; set; }

    public Currency()
    {
        Products = new HashSet<Product>();
        PaymentLogs = new HashSet<PaymentLog>();
    }

    public Currency(string name, string symbol) : this()
    {
        Name = name;
        Symbol = symbol;
    }
}
