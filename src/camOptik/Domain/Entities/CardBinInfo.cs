using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class CardBinInfo : Entity<Guid>
{
    public string BankName { get; set; }
    public string CardFamilyName { get; set; }

    public virtual ICollection<PaymentLog> PaymentLogs { get; set; }

    public CardBinInfo()
    {
        PaymentLogs = new HashSet<PaymentLog>();
    }

    public CardBinInfo(string bankName, string cardFamilyName) : this()
    {
        BankName = bankName;
        CardFamilyName = cardFamilyName;
    }
}
