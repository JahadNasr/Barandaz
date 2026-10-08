using Barandaz.Domian.Broker;
using Barandaz.Domian.Common;
using Barandaz.Domian.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public class BrokerConfiguration : IEntityTypeConfiguration<Domian.Broker.Broker>
    {
        public void Configure(EntityTypeBuilder<Domian.Broker.Broker> builder)
        {
            builder.ToTable("Brokers");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id)
                .HasConversion(id => id.Value, id => BrokerId.From(id))
                .ValueGeneratedNever();

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(x => x.LastName)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(x => x.FatherName)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(x => x.NationalCode)
                .IsRequired();

            builder.Property(x => x.Address)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.BornDate)
                .IsRequired();

            builder.Property(x => x.Address)
                .HasConversion(
                    ad => AddressConvertor.ToStringAddress(ad),
                    value => AddressConvertor.ToAddressClass(value)
                );

            builder.Property(x => x.BrokerNatualStatus)
                .HasConversion(
                    st => NaturalStatusConvertor.ToStringNatuarlStatus(st),
                    value => NaturalStatusConvertor.ToNatuarlStatus(value)
                );

            builder.HasMany<Domian.Offering.Offering>()
                .WithOne()           
                .HasForeignKey(s => s.SupplierBrokerId)     
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
             }
    }

    public static class AddressConvertor
    {
        public static string ToStringAddress(Address address) =>
            $"{address.Province}  _  {address.City}  _  {address.HomeAddress}";

        public static Address ToAddressClass(string address)
        {
            string[] splitAddress = address.Split('_');

            return address.Split('_').Length == 1 ?
                Address.Create(splitAddress[0].Trim(), "Unknown province", "Unknown city") :
                Address.Create(splitAddress[0].Trim(), splitAddress[1].Trim(), splitAddress[2]);
        }
    }

    public static class NaturalStatusConvertor
    {
        public static string ToStringNatuarlStatus(BrokerNatualStatus st) => st switch
        {
            BrokerNatualStatus.Natural => "حقیقی",
            BrokerNatualStatus.Legal => "حقوقی",
            _ => throw new ArgumentOutOfRangeException(nameof(st))

        };

        public static BrokerNatualStatus ToNatuarlStatus(string value) => value switch
        {
            "حقیقی" => BrokerNatualStatus.Natural,
            "حقوقی" => BrokerNatualStatus.Legal,
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }
}