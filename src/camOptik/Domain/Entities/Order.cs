using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class Order : Entity<Guid>
{
    public Guid CustomerAddressId { get; set; }
    public decimal TotalPrice { get; set; } // ürünlerin toplam fiyatı
    public decimal PaidPrice { get; set; } // müşterinin ödeyeceği asıl para burası. -> Taksit komisyonu + indirim + kargo + kampanya vs vs kısmını buradan halledeceksin.

    public virtual CustomerAddress? CustomerAddress { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; }
    public virtual ICollection<PaymentLog> PaymentLogs { get; set; }

    public Order()
    {
        OrderItems = new HashSet<OrderItem>();
        PaymentLogs = new HashSet<PaymentLog>();
    }

    public Order(Guid customerAddressId, decimal totalPrice, decimal paidPrice) : this()
    {
        CustomerAddressId = customerAddressId;
        TotalPrice = totalPrice;
        PaidPrice = paidPrice;
    }
}
