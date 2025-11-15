using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class PaymentProviderConfiguration : IEntityTypeConfiguration<PaymentProvider>
{
    public void Configure(EntityTypeBuilder<PaymentProvider> builder)
    {
        builder.ToTable("PaymentProviders").HasKey(pp => pp.Id);

        builder.Property(pp => pp.Id).HasColumnName("Id").IsRequired();
        builder.Property(pp => pp.Name).HasColumnName("Name").IsRequired();
        builder.Property(pp => pp.Code).HasColumnName("Code").IsRequired();
        builder.Property(pp => pp.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(pp => pp.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(pp => pp.DeletedDate).HasColumnName("DeletedDate");

        builder.HasMany(pp => pp.PaymentLogs);

        builder.HasQueryFilter(pp => !pp.DeletedDate.HasValue);
    }
}