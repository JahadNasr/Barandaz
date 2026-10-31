using Barandaz.Domian.Broker;
using Barandaz.Domian.BrokerCredit;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Customer.Events;
using Barandaz.Domian.Validity;
using Barandaz.Domian.Validity.Barandaz.Domian.Broker_Credit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public class BrokerCreditConfiguration : IEntityTypeConfiguration<Broker_Credit>
    {
        public void Configure(EntityTypeBuilder<Broker_Credit> builder)
        {
            builder.ToTable("BrokerCredits");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(
                    id => id.Value,
                    value => BrokerCreditId.From(value))
                .ValueGeneratedNever();

            builder.Property(x => x.BrokerId)
                .HasConversion(
                    id => id.Value,
                    value => BrokerId.From(value))
                .ValueGeneratedNever();


            builder.Property(x => x.CreditStatus)
                .HasConversion(
                    st => BrokerCreditStatusConvertor.ToString(st),
                    value => BrokerCreditStatusConvertor.FromString(value)
                )
                .HasMaxLength(20)
                .IsRequired();

            builder.OwnsOne(x => x.LockedCredit, m =>
            {
                m.Property(e => e.Amount).HasColumnName("LockedAmount");
                m.Property(e => e.Currency).HasColumnName("LockedCurrency");
            });

            builder.OwnsOne(x => x.TotalCredit, m =>
            {
                m.Property(e => e.Amount).HasColumnName("TotalCrditAmount");
                m.Property(e => e.Currency).HasColumnName("TotalCreditCurrency");
            });

            builder.OwnsMany(c => c.ActiveLocks, activeLock =>
            {
                activeLock.ToTable("ActiveLocks");
                activeLock.WithOwner().HasForeignKey("BrokerCreditId");
                activeLock.Property<long>("Id").ValueGeneratedOnAdd();
                activeLock.HasKey("Id");
                activeLock.Property(l => l.SupplyId).IsRequired();
                activeLock.Property(l => l.LockedAt).IsRequired();

                // Money داخل ActiveLock
                activeLock.OwnsOne(l => l.Amount, money =>
                {
                    money.Property(m => m.Amount)
                        .HasColumnName("Amount")
                        .HasPrecision(18, 2);
                    money.Property(m => m.Currency)
                        .HasColumnName("Currency")
                        .HasMaxLength(3);
                });
            });

            builder.HasOne<Domian.Broker.Broker>()
                .WithOne()
                .HasForeignKey<Broker_Credit>(x => x.BrokerId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public static class BrokerCreditStatusConvertor
    {
        public static string ToString(BrokerCreditStatus st) => st switch
        {
            BrokerCreditStatus.Active => "Active",
            BrokerCreditStatus.Inactive => "Inactive",
            _ => throw new ArgumentOutOfRangeException(nameof(st))
        };

        public static BrokerCreditStatus FromString(string value) => value switch
        {
            "Active" => BrokerCreditStatus.Active,
            "Inactive" => BrokerCreditStatus.Inactive,
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }
}
