using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class LensColorConfiguration : IEntityTypeConfiguration<LensColor>
{
    public void Configure(EntityTypeBuilder<LensColor> builder)
    {
        builder.ToTable("LensColors").HasKey(lc => lc.Id);

        builder.Property(lc => lc.Id).HasColumnName("Id").IsRequired();
        builder.Property(lc => lc.ColorId).HasColumnName("ColorId").IsRequired();
        builder.Property(lc => lc.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(lc => lc.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(lc => lc.DeletedDate).HasColumnName("DeletedDate");

        builder.HasOne(lc => lc.Color);

        builder.HasMany(lc => lc.LensInfos);

        builder.HasQueryFilter(lc => !lc.DeletedDate.HasValue);
    }
}