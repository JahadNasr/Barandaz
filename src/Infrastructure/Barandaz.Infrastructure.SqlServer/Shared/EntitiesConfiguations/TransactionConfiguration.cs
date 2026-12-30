using Barandaz.Domian.Transactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Barandaz.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    /// <summary>
    /// نگاشت جدول معاملات (Transactions) — این پیکربندی قبلاً وجود نداشت
    /// و ذخیره معاملات عملاً غیرفعال بود.
    /// </summary>
    public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.ToTable("Transactions");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(id => id.Value, value => TransactionId.From(value))
                .ValueGeneratedNever();

            builder.Property(x => x.OfferingId)
                .IsRequired();

            builder.Property(x => x.BuyerId)
                .IsRequired();

            builder.Property(x => x.SellerId)
                .IsRequired();

            builder.Property(x => x.BrokerId)
                .IsRequired(false);

            builder.Property(x => x.CreditLineId)
                .IsRequired(false);

            builder.Property(x => x.Quantity)
                .HasPrecision(18, 2);

            builder.Property(x => x.SettlementWindowDays)
                .IsRequired();

            builder.Property(x => x.Status)
                .HasConversion(
                    st => st.ToString(),
                    value => (TransactionStatus)System.Enum.Parse(typeof(TransactionStatus), value))
                .HasMaxLength(40)
                .IsRequired();

            builder.Property(x => x.EscrowReference)
                .HasMaxLength(100);

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.UpdatedAt)
                .IsRequired();

            /* Money به‌صورت Owned در ستون‌های مجزا */
            builder.OwnsOne(x => x.UnitPrice, m =>
            {
                m.Property(a => a.Amount).HasColumnName("UnitPrice_Amount").HasPrecision(18, 2);
                m.Property(a => a.Currency).HasColumnName("UnitPrice_Currency").HasMaxLength(3);
            });

            builder.OwnsOne(x => x.TotalAmount, m =>
            {
                m.Property(a => a.Amount).HasColumnName("TotalAmount_Amount").HasPrecision(18, 2);
                m.Property(a => a.Currency).HasColumnName("TotalAmount_Currency").HasMaxLength(3);
            });

            builder.OwnsOne(x => x.PlatformFee, m =>
            {
                m.Property(a => a.Amount).HasColumnName("PlatformFee_Amount").HasPrecision(18, 2);
                m.Property(a => a.Currency).HasColumnName("PlatformFee_Currency").HasMaxLength(3);
            });

            builder.OwnsOne(x => x.NetToSeller, m =>
            {
                m.Property(a => a.Amount).HasColumnName("NetToSeller_Amount").HasPrecision(18, 2);
                m.Property(a => a.Currency).HasColumnName("NetToSeller_Currency").HasMaxLength(3);
            });

            /* ایندکس‌های کاربردی */
            builder.HasIndex(x => x.BrokerId)
                .HasDatabaseName("IX_Transactions_BrokerId");

            builder.HasIndex(x => x.BuyerId)
                .HasDatabaseName("IX_Transactions_BuyerId");

            builder.HasIndex(x => x.OfferingId)
                .HasDatabaseName("IX_Transactions_OfferingId");
        }
    }
}
