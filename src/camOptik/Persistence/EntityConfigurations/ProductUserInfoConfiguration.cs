using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class ProductUserInfoConfiguration : IEntityTypeConfiguration<ProductUserInfo>
{
    public void Configure(EntityTypeBuilder<ProductUserInfo> builder)
    {
        builder.ToTable("ProductUserInfoes").HasKey(pui => pui.Id);

        builder.Property(pui => pui.Id).HasColumnName("Id").IsRequired();
        builder.Property(pui => pui.ProductId).HasColumnName("ProductId").IsRequired();
        builder.Property(pui => pui.Description).HasColumnName("Description").IsRequired();
        builder.Property(pui => pui.SecurityWarning).HasColumnName("SecurityWarning").IsRequired();
        builder.Property(pui => pui.InstructionForUse).HasColumnName("InstructionForUse").IsRequired();
        builder.Property(pui => pui.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(pui => pui.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(pui => pui.DeletedDate).HasColumnName("DeletedDate");

        builder.HasOne(pui => pui.Product);

        builder.HasQueryFilter(pui => !pui.DeletedDate.HasValue);
    }
}