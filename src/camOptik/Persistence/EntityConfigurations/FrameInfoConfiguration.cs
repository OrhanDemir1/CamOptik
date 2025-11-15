using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class FrameInfoConfiguration : IEntityTypeConfiguration<FrameInfo>
{
    public void Configure(EntityTypeBuilder<FrameInfo> builder)
    {
        builder.ToTable("FrameInfoes").HasKey(fi => fi.Id);

        builder.Property(fi => fi.Id).HasColumnName("Id").IsRequired();
        builder.Property(fi => fi.FrameColorId).HasColumnName("FrameColorId").IsRequired();
        builder.Property(fi => fi.FrameShapeId).HasColumnName("FrameShapeId").IsRequired();
        builder.Property(fi => fi.FrameMaterialId).HasColumnName("FrameMaterialId").IsRequired();
        builder.Property(fi => fi.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(fi => fi.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(fi => fi.DeletedDate).HasColumnName("DeletedDate");

        builder.HasOne(fi => fi.FrameColor);
        builder.HasOne(fi => fi.FrameShape);
        builder.HasOne(fi => fi.FrameMaterial);

        builder.HasMany(fi => fi.ProductDetails);

        builder.HasQueryFilter(fi => !fi.DeletedDate.HasValue);
    }
}