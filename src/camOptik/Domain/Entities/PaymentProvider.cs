using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class PaymentProvider : Entity<int>
{
    public string Name { get; set; } // "Iyzipay", "PayTR"
    public string Code { get; set; }  // "iyzico", "paytr"

    public virtual ICollection<PaymentLog> PaymentLogs { get; set; }

    public PaymentProvider()
    {
        PaymentLogs = new HashSet<PaymentLog>();
    }

    public PaymentProvider(string name, string code) : this()
    {
        Name = name;
        Code = code;
    }
}
