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

            builder.Property(x => x.TotalCredit).IsRequired();
            builder.Property(x => x.LockedCredit).IsRequired();

            builder.Property(x => x.CreditStatus)
                .HasConversion(
                    st => BrokerCreditStatusConvertor.ToString(st),
                    value => BrokerCreditStatusConvertor.FromString(value)
                )
                .HasMaxLength(20)
                .IsRequired();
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
