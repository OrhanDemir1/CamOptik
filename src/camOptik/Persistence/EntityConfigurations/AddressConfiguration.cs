using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.ToTable("Addresses").HasKey(a => a.Id);

        builder.Property(a => a.Id).HasColumnName("Id").IsRequired();
        builder.Property(a => a.StreetId).HasColumnName("StreetId").IsRequired();
        builder.Property(a => a.BuildingNumber).HasColumnName("BuildingNumber");
        builder.Property(a => a.Floor).HasColumnName("Floor");
        builder.Property(a => a.ApartmentNumber).HasColumnName("ApartmentNumber");
        builder.Property(a => a.ApartmentName).HasColumnName("ApartmentName");
        builder.Property(a => a.AdditionalInfo).HasColumnName("AdditionalInfo");
        builder.Property(a => a.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(a => a.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(a => a.DeletedDate).HasColumnName("DeletedDate");

        builder.HasOne(a => a.Street);

        builder.HasMany(a => a.CustomerAddresses);

        builder.HasQueryFilter(a => !a.DeletedDate.HasValue);
    }
}