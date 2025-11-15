using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class FrameColorConfiguration : IEntityTypeConfiguration<FrameColor>
{
    public void Configure(EntityTypeBuilder<FrameColor> builder)
    {
        builder.ToTable("FrameColors").HasKey(fc => fc.Id);

        builder.Property(fc => fc.Id).HasColumnName("Id").IsRequired();
        builder.Property(fc => fc.ColorId).HasColumnName("ColorId").IsRequired();
        builder.Property(fc => fc.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(fc => fc.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(fc => fc.DeletedDate).HasColumnName("DeletedDate");

        builder.HasOne(fc => fc.Color);

        builder.HasMany(fc => fc.FrameInfos);

        builder.HasQueryFilter(fc => !fc.DeletedDate.HasValue);
    }
}