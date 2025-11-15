using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class ProductDetailConfiguration : IEntityTypeConfiguration<ProductDetail>
{
    public void Configure(EntityTypeBuilder<ProductDetail> builder)
    {
        builder.ToTable("ProductDetails").HasKey(pd => pd.Id);

        builder.Property(pd => pd.Id).HasColumnName("Id").IsRequired();
        builder.Property(pd => pd.ProductId).HasColumnName("ProductId").IsRequired();
        builder.Property(pd => pd.ModelId).HasColumnName("ModelId").IsRequired();
        builder.Property(pd => pd.ProductColorId).HasColumnName("ProductColorId").IsRequired();
        builder.Property(pd => pd.LensInfoId).HasColumnName("LensInfoId").IsRequired();
        builder.Property(pd => pd.FrameInfoId).HasColumnName("FrameInfoId").IsRequired();
        builder.Property(pd => pd.OriginId).HasColumnName("OriginId").IsRequired();
        builder.Property(pd => pd.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(pd => pd.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(pd => pd.DeletedDate).HasColumnName("DeletedDate");

        builder.HasOne(pd => pd.Product);
        builder.HasOne(pd => pd.Model);
        builder.HasOne(pd => pd.ProductColor);
        builder.HasOne(pd => pd.LensInfo);
        builder.HasOne(pd => pd.FrameInfo);
        builder.HasOne(pd => pd.Origin);
        builder.HasOne(pd => pd.ProductDetailProperty);

        builder.HasMany(pd => pd.ProductDegrades);

        builder.HasQueryFilter(pd => !pd.DeletedDate.HasValue);
    }
}