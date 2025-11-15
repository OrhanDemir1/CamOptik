using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class PaymentLogConfiguration : IEntityTypeConfiguration<PaymentLog>
{
    public void Configure(EntityTypeBuilder<PaymentLog> builder)
    {
        builder.ToTable("PaymentLogs").HasKey(pl => pl.Id);

        builder.Property(pl => pl.Id).HasColumnName("Id").IsRequired();
        builder.Property(pl => pl.OrderId).HasColumnName("OrderId").IsRequired();
        builder.Property(pl => pl.CurrencyId).HasColumnName("CurrencyId").IsRequired();
        builder.Property(pl => pl.CardBinInfoId).HasColumnName("CardBinInfoId").IsRequired();
        builder.Property(pl => pl.PaymentProviderId).HasColumnName("PaymentProviderId").IsRequired();
        builder.Property(pl => pl.ConversationId).HasColumnName("ConversationId").IsRequired();
        builder.Property(pl => pl.ProviderTransactionId).HasColumnName("ProviderTransactionId");
        builder.Property(pl => pl.PaymentId).HasColumnName("PaymentId").IsRequired();
        builder.Property(pl => pl.InstallmentNumber).HasColumnName("InstallmentNumber").IsRequired();
        builder.Property(pl => pl.InstallmentPrice).HasColumnName("InstallmentPrice").IsRequired();
        builder.Property(pl => pl.TotalPrice).HasColumnName("TotalPrice").IsRequired();
        builder.Property(pl => pl.PaidPrice).HasColumnName("PaidPrice").IsRequired();
        builder.Property(pl => pl.Status).HasColumnName("Status").IsRequired();
        builder.Property(pl => pl.IsSuccess).HasColumnName("IsSuccess").IsRequired();
        builder.Property(pl => pl.ErrorCode).HasColumnName("ErrorCode");
        builder.Property(pl => pl.ErrorMessage).HasColumnName("ErrorMessage");
        builder.Property(pl => pl.RawRequest).HasColumnName("RawRequest");
        builder.Property(pl => pl.RawResponse).HasColumnName("RawResponse");
        builder.Property(pl => pl.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(pl => pl.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(pl => pl.DeletedDate).HasColumnName("DeletedDate");

        builder.HasOne(pl => pl.Order);
        builder.HasOne(pl => pl.Currency);
        builder.HasOne(pl => pl.CardBinInfo);
        builder.HasOne(pl => pl.PaymentProvider);

        builder.HasQueryFilter(pl => !pl.DeletedDate.HasValue);
    }
}