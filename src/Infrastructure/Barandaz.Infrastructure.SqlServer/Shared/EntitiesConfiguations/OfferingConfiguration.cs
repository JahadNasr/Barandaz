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

            builder.ToTable("Customers");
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
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(x => x.DeliveryLocation).IsRequired();

            builder.OwnsOne(x => x.QualityGrade, q =>
            {
                q.Property(a => a.StandardId).HasColumnName("StandardId");
                q.Property(a => a.GradeName).HasColumnName("GradeName");
            });

            builder.OwnsOne(x => x.TotalWeight, t =>
            {
                t.Property(a => a.Value + " " + a.Unit).HasColumnName("TotalWeight");
            });

            builder.OwnsOne(x => x.SoldWeight, t =>
            {
                t.Property(a => a.Value + " " + a.Unit).HasColumnName("SoldWeight");
            });

            builder.OwnsOne(x => x.ReservedWeight, t =>
            {
                t.Property(a => a.Value + " " + a.Unit).HasColumnName("ReservedWeight");
            });

            builder.OwnsOne(x => x.AvailableWeight, t =>
            {
                t.Property(a => a.Value + " " + a.Unit).HasColumnName("AvailableWeight");
            });

            builder.OwnsOne(x => x.MinimumOrderWeight, t =>
            {
                t.Property(a => a.Value + " " + a.Unit).HasColumnName("MinimumOrderWeight");
            });

            builder.OwnsOne(x => x.BasePrice, t =>
            {
                t.Property(a => a.Amount + " " + a.Currency).HasColumnName("BasePrice");
            });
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
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }
}
