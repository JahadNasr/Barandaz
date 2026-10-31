using Barandaz.Domian.BrokerCredit;
using Barandaz.Domian.Validity;
using Barandaz.Domian.Wallet;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public class WalletConfiguration : IEntityTypeConfiguration<Domian.Wallet.Wallet>
    {
        public void Configure(EntityTypeBuilder<Domian.Wallet.Wallet> builder)
        {
            builder.ToTable("Wallets");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(
                    id => id.Value,
                    value => WalletId.From(value))
                .ValueGeneratedNever();

            builder.OwnsOne(x => x.Balance, m =>
            {
                m.Property(e => e.Amount).HasColumnName("BalenceAmount");
                m.Property(e => e.Currency).HasColumnName("BalenceCurrency");
            });

            builder.Property(x => x.Status)
                .HasConversion(
                    st => WalletStatusConvertor.ToString(st),
                    value => WalletStatusConvertor.FromString(value)
                )
                .HasMaxLength(20)
                .IsRequired();

            builder.HasOne<Domian.Customer.Customer>()
                .WithOne()
                .HasForeignKey<Domian.Wallet.Wallet>(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.Transactions)
                .WithOne()
                .HasForeignKey(x => x.WalletId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public static class WalletStatusConvertor
    {
        public static string ToString(WalletStatus st) => st switch
        {
            WalletStatus.Active => "Active",
            WalletStatus.Inactive => "Inactive",
            WalletStatus.InProgress => "InProgress",
            WalletStatus.Blocked => "Blocked",
            _ => throw new ArgumentOutOfRangeException(nameof(st))
        };

        public static WalletStatus FromString(string value) => value switch
        {
            "Active" => WalletStatus.Active,
            "Inactive" => WalletStatus.Inactive,
            "InProgress" => WalletStatus.InProgress,
            "InactiBlockedve" => WalletStatus.Blocked,
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }
}
