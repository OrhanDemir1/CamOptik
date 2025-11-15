using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class FrameMaterialConfiguration : IEntityTypeConfiguration<FrameMaterial>
{
    public void Configure(EntityTypeBuilder<FrameMaterial> builder)
    {
        builder.ToTable("FrameMaterials").HasKey(fm => fm.Id);

        builder.Property(fm => fm.Id).HasColumnName("Id").IsRequired();
        builder.Property(fm => fm.MaterialId).HasColumnName("MaterialId").IsRequired();
        builder.Property(fm => fm.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(fm => fm.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(fm => fm.DeletedDate).HasColumnName("DeletedDate");

        builder.HasOne(fm => fm.Material);

        builder.HasMany(fm => fm.FrameInfos);

        builder.HasQueryFilter(fm => !fm.DeletedDate.HasValue);
    }
}