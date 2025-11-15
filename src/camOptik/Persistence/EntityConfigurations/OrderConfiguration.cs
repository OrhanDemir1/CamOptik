using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders").HasKey(o => o.Id);

        builder.Property(o => o.Id).HasColumnName("Id").IsRequired();
        builder.Property(o => o.CustomerAddressId).HasColumnName("CustomerAddressId").IsRequired();
        builder.Property(o => o.TotalPrice).HasColumnName("TotalPrice").IsRequired();
        builder.Property(o => o.PaidPrice).HasColumnName("PaidPrice").IsRequired();
        builder.Property(o => o.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(o => o.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(o => o.DeletedDate).HasColumnName("DeletedDate");

        builder.HasOne(o => o.CustomerAddress);

        builder.HasMany(o => o.OrderItems);
        builder.HasMany(o => o.PaymentLogs);

        builder.HasQueryFilter(o => !o.DeletedDate.HasValue);
    }
}