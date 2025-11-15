using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class CartItem : Entity<Guid>
{
    public Guid CartId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }

    public virtual Cart? Cart { get; set; }
    public virtual Product? Product { get; set; }

    public CartItem() { }

    public CartItem(Guid cartId, Guid productId, int quantity) : this()
    {
        CartId = cartId;
        ProductId = productId;
        Quantity = quantity;
    }
}