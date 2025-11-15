using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class LensInfoConfiguration : IEntityTypeConfiguration<LensInfo>
{
    public void Configure(EntityTypeBuilder<LensInfo> builder)
    {
        builder.ToTable("LensInfoes").HasKey(li => li.Id);

        builder.Property(li => li.Id).HasColumnName("Id").IsRequired();
        builder.Property(li => li.LensColorId).HasColumnName("LensColorId").IsRequired();
        builder.Property(li => li.LensMaterialId).HasColumnName("LensMaterialId").IsRequired();
        builder.Property(li => li.Size).HasColumnName("Size").IsRequired();
        builder.Property(li => li.Measurement).HasColumnName("Measurement").IsRequired();
        builder.Property(li => li.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(li => li.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(li => li.DeletedDate).HasColumnName("DeletedDate");

        builder.HasOne(li => li.LensColor);
        builder.HasOne(li => li.LensMaterial);

        builder.HasMany(li => li.ProductDetails);

        builder.HasQueryFilter(li => !li.DeletedDate.HasValue);
    }
}