using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        builder.ToTable("Carts").HasKey(c => c.Id);

        builder.Property(c => c.Id).HasColumnName("Id").IsRequired();
        builder.Property(c => c.CustomerId).HasColumnName("CustomerId").IsRequired();
        builder.Property(c => c.TotalPrice).HasColumnName("TotalPrice").IsRequired();
        builder.Property(c => c.PaidPrice).HasColumnName("PaidPrice").IsRequired();
        builder.Property(c => c.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(c => c.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(c => c.DeletedDate).HasColumnName("DeletedDate");

        builder.HasOne(c => c.Customer);

        builder.HasMany(c => c.CartItems);

        builder.HasQueryFilter(c => !c.DeletedDate.HasValue);
    }
}