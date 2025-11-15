using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class Cart : Entity<Guid>
{
    public Guid CustomerId { get; set; }
    public decimal TotalPrice { get; set; } // ürünlerin toplam fiyatı
    public decimal PaidPrice { get; set; } // müşterinin ödeyeceği asıl para burası. -> Taksit komisyonu + indirim + kargo + kampanya vs vs kısmını buradan halledeceksin.

    public virtual Customer? Customer { get; set; }

    public virtual ICollection<CartItem> CartItems { get; set; }

    public Cart()
    {
        CartItems = new HashSet<CartItem>();
    }

    public Cart(Guid customerId, decimal totalPrice, decimal paidPrice) : this()
    {
        CustomerId = customerId;
        TotalPrice = totalPrice;
        PaidPrice = paidPrice;
    }
}
