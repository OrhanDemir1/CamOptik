using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class CardBinInfoConfiguration : IEntityTypeConfiguration<CardBinInfo>
{
    public void Configure(EntityTypeBuilder<CardBinInfo> builder)
    {
        builder.ToTable("CardBinInfoes").HasKey(cbi => cbi.Id);

        builder.Property(cbi => cbi.Id).HasColumnName("Id").IsRequired();
        builder.Property(cbi => cbi.BankName).HasColumnName("BankName").IsRequired();
        builder.Property(cbi => cbi.CardFamilyName).HasColumnName("CardFamilyName").IsRequired();
        builder.Property(cbi => cbi.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(cbi => cbi.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(cbi => cbi.DeletedDate).HasColumnName("DeletedDate");

        builder.HasMany(cbi => cbi.PaymentLogs);

        builder.HasQueryFilter(cbi => !cbi.DeletedDate.HasValue);
    }
}