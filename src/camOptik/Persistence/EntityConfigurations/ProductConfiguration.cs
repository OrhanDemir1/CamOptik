using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products").HasKey(p => p.Id);

        builder.Property(p => p.Id).HasColumnName("Id").IsRequired();
        builder.Property(p => p.CategoryId).HasColumnName("CategoryId").IsRequired();
        builder.Property(p => p.BrandId).HasColumnName("BrandId").IsRequired();
        builder.Property(p => p.AgeSegmentId).HasColumnName("AgeSegmentId").IsRequired();
        builder.Property(p => p.GenderId).HasColumnName("GenderId").IsRequired();
        builder.Property(p => p.CurrencyId).HasColumnName("CurrencyId").IsRequired();
        builder.Property(p => p.Name).HasColumnName("Name").IsRequired();
        builder.Property(p => p.Price).HasColumnName("Price").IsRequired();
        builder.Property(p => p.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(p => p.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(p => p.DeletedDate).HasColumnName("DeletedDate");

        builder.HasOne(p => p.Category);
        builder.HasOne(p => p.Brand);
        builder.HasOne(p => p.AgeSegment);
        builder.HasOne(p => p.Gender);
        builder.HasOne(p => p.Currency);
        builder.HasOne(p => p.ProductDetail);

        builder.HasMany(p => p.ProductImages);
        builder.HasMany(p => p.ProductUserInfos);
        builder.HasMany(p => p.CartItems);
        builder.HasMany(p => p.OrderItems);

        builder.HasQueryFilter(p => !p.DeletedDate.HasValue);
    }
}