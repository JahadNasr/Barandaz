using Barandaz.Domian.Broker;
using Barandaz.Domian.Customer.Events;
using Barandaz.Domian.Offering;
using Barandaz.Domian.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public class OfferingConfiguration : IEntityTypeConfiguration<Offering>
    {
        public void Configure(EntityTypeBuilder<Offering> builder)
        {

            builder.ToTable("Offerings");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(
                    id => id.Value,
                    value => OfferingId.From(value)
                );

            builder.Property(x => x.Settlement)
                .HasConversion(
                    type => SettlementTypeConvertor.ToString(type),
                    value => SettlementTypeConvertor.FromString(value)
                )
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(x => x.CommissionPayer)
                .HasConversion(
                    type => CommissionPayerConvertor.ToString(type),
                    value => CommissionPayerConvertor.FromString(value)
                )
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(x => x.SupplyChannel)
                .HasConversion(
                    type => SupplyChanelConvertor.ToString(type),
                    value => SupplyChanelConvertor.FromString(value)
                )
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(x => x.Status)
                .HasConversion(
                    type => OfferingStatussConvertor.ToString(type),
                    value => OfferingStatussConvertor.FromString(value)
                )
                .HasMaxLength(30)
                .IsRequired();

            builder.OwnsOne(x => x.QualityGrade, q =>
            {
                q.Property(a => a.StandardId).HasColumnName("StandardId");
                q.Property(a => a.GradeName).HasColumnName("GradeName");
            });

            builder.OwnsOne(x => x.DeliveryLocation, q =>
            {
                q.Property(a => a.Province).HasColumnName("DeliveryProvince");
                q.Property(a => a.City).HasColumnName("DeliveryCity");
                q.Property(a => a.HomeAddress).HasColumnName("DeliveryAddress");
            });

            builder.OwnsOne(x => x.TotalWeight, t =>
            {
                t.Property(a => a.Value).HasColumnName("TotalWeight_Value").HasPrecision(18, 3);
                t.Property(a => a.Unit).HasColumnName("TotalWeight_Unit").HasMaxLength(20);
            });

            builder.OwnsOne(x => x.SoldWeight, t =>
            {
                t.Property(a => a.Value).HasColumnName("SoldWeight_Value").HasPrecision(18, 3);
                t.Property(a => a.Unit).HasColumnName("SoldWeight_Unit").HasMaxLength(20);
            });

            builder.OwnsOne(x => x.ReservedWeight, t =>
            {
                t.Property(a => a.Value).HasColumnName("ReservedWeight_Value").HasPrecision(18, 3);
                t.Property(a => a.Unit).HasColumnName("ReservedWeight_Unit").HasMaxLength(20);
            });

            builder.OwnsOne(x => x.MinimumOrderWeight, t =>
            {
                t.Property(a => a.Value).HasColumnName("MinimumOrderWeight_Value").HasPrecision(18, 3);
                t.Property(a => a.Unit).HasColumnName("MinimumOrderWeight_Unit").HasMaxLength(20);
            });

            builder.OwnsOne(x => x.BasePrice, t =>
            {
                t.Property(a => a.Amount).HasColumnName("BasePrice_Amount").HasPrecision(18, 2);
                t.Property(a => a.Currency).HasColumnName("BasePrice_Currency").HasMaxLength(3);
            });

            builder.OwnsOne(x => x.ProductType, t =>
            {
                t.Property(a => a.Name).HasColumnName("ProductName");
                t.Property(a => a.HSCode).HasColumnName("ProductHSCode");
            });

            builder.Ignore(x => x.AvailableWeight);
        }
    }

    public static class SettlementTypeConvertor
    {
        public static string ToString(SettlementType type) => type switch
        {
            SettlementType.Cash => "Cash",
            SettlementType.Forward => "Forward",
            SettlementType.Credit => "Credit",
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };

        public static SettlementType FromString(string value) => value switch
        {
            "Cash" => SettlementType.Cash,
            "Forward" => SettlementType.Forward,
            "Credit" => SettlementType.Credit,
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }

    public static class SupplyChanelConvertor
    {
        public static string ToString(SupplyChannel type) => type switch
        {
            SupplyChannel.Direct => "Direct",
            SupplyChannel.SeedKava => "SeedKava",
            SupplyChannel.ThirdParty => "ThirdParty",
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };

        public static SupplyChannel FromString(string value) => value switch
        {
            "Direct" => SupplyChannel.Direct,
            "SeedKava" => SupplyChannel.SeedKava,
            "ThirdParty" => SupplyChannel.ThirdParty,
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }

    public static class CommissionPayerConvertor
    {
        public static string ToString(CommissionPayer type) => type switch
        {
            CommissionPayer.Seller => "Seller",
            CommissionPayer.Buyer => "Buyer",
            CommissionPayer.Shared => "Shared",
            CommissionPayer.Exempt => "Exempt",
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };

        public static CommissionPayer FromString(string value) => value switch
        {
            "Seller" => CommissionPayer.Seller,
            "Buyer" => CommissionPayer.Buyer,
            "Shared" => CommissionPayer.Shared,
            "Exempt" => CommissionPayer.Exempt,
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }

    public static class OfferingStatussConvertor
    {
        public static string ToString(OfferingStatus type) => type switch
        {
            OfferingStatus.Draft => "Draft",
            OfferingStatus.PendingApproval => "PendingApproval",
            OfferingStatus.ReadyForBoard => "ReadyForBoard",
            OfferingStatus.Available => "Available",
            OfferingStatus.PartiallyReserved => "PartiallyReserved",
            OfferingStatus.FullyReserved => "FullyReserved",
            OfferingStatus.Sold => "Sold",
            OfferingStatus.Aggregated => "Aggregated",
            OfferingStatus.Expired => "Expired",
            OfferingStatus.Canceled => "Canceled",
            OfferingStatus.ModificationRquirement => "ModificationRquirement",
            OfferingStatus.PendingToBrokerApproval => "PendingToBrokerApproval",
            OfferingStatus.ApprovedByBroker => "ApprovedByBroker",
            OfferingStatus.RejectedByBroker => "RejectedByBroker",
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };

        public static OfferingStatus FromString(string value) => value switch
        {
            "Draft" => OfferingStatus.Draft,
            "PendingApproval" => OfferingStatus.PendingApproval,
            "ReadyForBoard" => OfferingStatus.ReadyForBoard,
            "Available" => OfferingStatus.Available,
            "PartiallyReserved" => OfferingStatus.PartiallyReserved,
            "FullyReserved" => OfferingStatus.FullyReserved,
            "Sold" => OfferingStatus.Sold,
            "Aggregated" => OfferingStatus.Aggregated,
            "Expired" => OfferingStatus.Expired,
            "Canceled" => OfferingStatus.Canceled,
            "ModificationRquirement" => OfferingStatus.ModificationRquirement,
            "PendingToBrokerApproval" => OfferingStatus.PendingToBrokerApproval,
            "ApprovedByBroker" => OfferingStatus.ApprovedByBroker,
            "RejectedByBroker" => OfferingStatus.RejectedByBroker,
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }
}
