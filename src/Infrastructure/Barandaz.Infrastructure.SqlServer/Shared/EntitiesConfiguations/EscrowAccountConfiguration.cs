using Barandaz.Domian.CreditLine;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Customer.Events;
using Barandaz.Domian.EscrowAccount;
using Barandaz.Domian.Transactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public class EscrowAccountConfiguration : IEntityTypeConfiguration<Domian.EscrowAccount.EscrowAccount>
    {
        public void Configure(EntityTypeBuilder<EscrowAccount> builder)
        {
            builder.ToTable("EscrowAccount");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(
                    id => id.Value,
                    value => EscrowAccountId.From(value))
                .ValueGeneratedNever();

            builder.Property(x => x.TransactionId)
                .HasConversion(
                    id => id.Value,
                    value => TransactionId.From(value))
                .ValueGeneratedNever();

            builder.OwnsOne(x => x.LockedAmount, m =>
            {
                m.Property(p => p.Amount).HasColumnName("LocedAmount");
                m.Property(p => p.Currency).HasColumnName("LocedCurrency");
            });

        }
    }

    public static class EscrowStatusConvertor
    {
        public static string ToString(EscrowStatus role) => role switch
        {
            EscrowStatus.Opened => "Opened",
            EscrowStatus.Locked => "Locked",
            EscrowStatus.Settled => "Settled",
            EscrowStatus.Released => "Released",
            EscrowStatus.Cancelled => "Cancelled",
            _ => throw new ArgumentOutOfRangeException(nameof(role))
        };

        public static EscrowStatus FromString(string value) => value switch
        {
            "Opened" => EscrowStatus.Opened,
            "Locked" => EscrowStatus.Locked,
            "Settled" => EscrowStatus.Settled,
            "Released" => EscrowStatus.Released,
            "Cancelled" => EscrowStatus.Cancelled,
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }
}
