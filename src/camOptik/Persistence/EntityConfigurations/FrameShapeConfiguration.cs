using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class FrameShapeConfiguration : IEntityTypeConfiguration<FrameShape>
{
    public void Configure(EntityTypeBuilder<FrameShape> builder)
    {
        builder.ToTable("FrameShapes").HasKey(fs => fs.Id);

        builder.Property(fs => fs.Id).HasColumnName("Id").IsRequired();
        builder.Property(fs => fs.Name).HasColumnName("Name").IsRequired();
        builder.Property(fs => fs.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(fs => fs.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(fs => fs.DeletedDate).HasColumnName("DeletedDate");

        builder.HasMany(fs => fs.FrameInfos);

        builder.HasQueryFilter(fs => !fs.DeletedDate.HasValue);
    }
}