using Barandaz.Domian.Common;
using Barandaz.Domian.Transactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Barandaz.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.ToTable("Transactions");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(id => id.Value, value => TransactionId.From(value));

            builder.Property(x => x.Status)
                .HasConversion(
                    type => type.ToString(),
                    value => (TransactionStatus)System.Enum.Parse(typeof(TransactionStatus), value))
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(x => x.EscrowReference).HasMaxLength(100);

            builder.OwnsOne(x => x.UnitPrice, t =>
            {
                t.Property(a => a.Amount).HasColumnName("UnitPrice_Amount").HasPrecision(18, 2);
                t.Property(a => a.Currency).HasColumnName("UnitPrice_Currency").HasMaxLength(3);
            });

            builder.OwnsOne(x => x.TotalAmount, t =>
            {
                t.Property(a => a.Amount).HasColumnName("TotalAmount_Amount").HasPrecision(18, 2);
                t.Property(a => a.Currency).HasColumnName("TotalAmount_Currency").HasMaxLength(3);
            });

            builder.OwnsOne(x => x.PlatformFee, t =>
            {
                t.Property(a => a.Amount).HasColumnName("PlatformFee_Amount").HasPrecision(18, 2);
                t.Property(a => a.Currency).HasColumnName("PlatformFee_Currency").HasMaxLength(3);
            });

            builder.OwnsOne(x => x.NetToSeller, t =>
            {
                t.Property(a => a.Amount).HasColumnName("NetToSeller_Amount").HasPrecision(18, 2);
                t.Property(a => a.Currency).HasColumnName("NetToSeller_Currency").HasMaxLength(3);
            });

            // رویدادهای دامنه ذخیره نمی‌شوند
            builder.Ignore(x => x.DomainEvents);
        }
    }
}
