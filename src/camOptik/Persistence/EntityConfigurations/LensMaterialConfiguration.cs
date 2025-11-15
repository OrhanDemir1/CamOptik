using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class LensMaterialConfiguration : IEntityTypeConfiguration<LensMaterial>
{
    public void Configure(EntityTypeBuilder<LensMaterial> builder)
    {
        builder.ToTable("LensMaterials").HasKey(lm => lm.Id);

        builder.Property(lm => lm.Id).HasColumnName("Id").IsRequired();
        builder.Property(lm => lm.MaterialId).HasColumnName("MaterialId").IsRequired();
        builder.Property(lm => lm.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(lm => lm.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(lm => lm.DeletedDate).HasColumnName("DeletedDate");

        builder.HasOne(lm => lm.Material);
        
        builder.HasMany(lm => lm.LensInfos);

        builder.HasQueryFilter(lm => !lm.DeletedDate.HasValue);
    }
}