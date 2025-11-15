using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class ProductDetailPropertyConfiguration : IEntityTypeConfiguration<ProductDetailProperty>
{
    public void Configure(EntityTypeBuilder<ProductDetailProperty> builder)
    {
        builder.ToTable("ProductDetailProperties").HasKey(pdp => pdp.Id);

        builder.Property(pdp => pdp.Id).HasColumnName("Id").IsRequired();
        builder.Property(pdp => pdp.ProductDetailId).HasColumnName("ProductDetailId").IsRequired();
        builder.Property(pdp => pdp.ProductCode).HasColumnName("ProductCode").IsRequired();
        builder.Property(pdp => pdp.BridgeWidth).HasColumnName("BridgeWidth").IsRequired();
        builder.Property(pdp => pdp.TempleLength).HasColumnName("TempleLength").IsRequired();
        builder.Property(pdp => pdp.Measurement).HasColumnName("Measurement").IsRequired();
        builder.Property(pdp => pdp.Star).HasColumnName("Star").IsRequired();
        builder.Property(pdp => pdp.Mirror).HasColumnName("Mirror").IsRequired();
        builder.Property(pdp => pdp.Polarize).HasColumnName("Polarize").IsRequired();
        builder.Property(pdp => pdp.UvProtection).HasColumnName("UvProtection").IsRequired();
        builder.Property(pdp => pdp.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(pdp => pdp.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(pdp => pdp.DeletedDate).HasColumnName("DeletedDate");

        builder.HasOne(pdp => pdp.ProductDetail);

        builder.HasQueryFilter(pdp => !pdp.DeletedDate.HasValue);
    }
}