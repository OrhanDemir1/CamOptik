using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class ProductDegradeConfiguration : IEntityTypeConfiguration<ProductDegrade>
{
    public void Configure(EntityTypeBuilder<ProductDegrade> builder)
    {
        builder.ToTable("ProductDegrades").HasKey(pd => pd.Id);

        builder.Property(pd => pd.Id).HasColumnName("Id").IsRequired();
        builder.Property(pd => pd.ProductDetailId).HasColumnName("ProductDetailId").IsRequired();
        builder.Property(pd => pd.Degrade).HasColumnName("Degrade").IsRequired();
        builder.Property(pd => pd.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(pd => pd.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(pd => pd.DeletedDate).HasColumnName("DeletedDate");

        builder.HasOne(pd => pd.ProductDetail);

        builder.HasQueryFilter(pd => !pd.DeletedDate.HasValue);
    }
}