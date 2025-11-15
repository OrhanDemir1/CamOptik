using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class OrderItem : Entity<Guid>
{
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }

    public virtual Order? Order { get; set; }
    public virtual Product? Product { get; set; }

    public OrderItem() { }

    public OrderItem(Guid orderId, Guid productId, string productName, decimal price, int quantity) : this()
    {
        OrderId = orderId;
        ProductId = productId;
        ProductName = productName;
        Price = price;
        Quantity = quantity;
    }
}
