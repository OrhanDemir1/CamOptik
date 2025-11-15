using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class CustomerAddressConfiguration : IEntityTypeConfiguration<CustomerAddress>
{
    public void Configure(EntityTypeBuilder<CustomerAddress> builder)
    {
        builder.ToTable("CustomerAddresses").HasKey(ca => ca.Id);

        builder.Property(ca => ca.Id).HasColumnName("Id").IsRequired();
        builder.Property(ca => ca.CustomerId).HasColumnName("CustomerId").IsRequired();
        builder.Property(ca => ca.AddressId).HasColumnName("AddressId").IsRequired();
        builder.Property(ca => ca.Title).HasColumnName("Title").IsRequired();
        builder.Property(ca => ca.IsDefault).HasColumnName("IsDefault").IsRequired();
        builder.Property(ca => ca.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(ca => ca.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(ca => ca.DeletedDate).HasColumnName("DeletedDate");

        builder.HasOne(ca => ca.Customer);
        builder.HasOne(ca => ca.Address);

        builder.HasMany(ca => ca.Orders);

        builder.HasQueryFilter(ca => !ca.DeletedDate.HasValue);
    }
}