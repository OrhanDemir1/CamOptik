using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class AgeSegmentConfiguration : IEntityTypeConfiguration<AgeSegment>
{
    public void Configure(EntityTypeBuilder<AgeSegment> builder)
    {
        builder.ToTable("AgeSegments").HasKey(ages => ages.Id);

        builder.Property(ages => ages.Id).HasColumnName("Id").IsRequired();
        builder.Property(ages => ages.Name).HasColumnName("Name").IsRequired();
        builder.Property(ages => ages.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(ages => ages.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(ages => ages.DeletedDate).HasColumnName("DeletedDate");

        builder.HasMany(ages => ages.Products);

        builder.HasQueryFilter(ages => !ages.DeletedDate.HasValue);
    }
}