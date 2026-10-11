using Barandaz.Domian.CreditLine;
using Barandaz.Domian.Customer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public class CreditLineConfiguration : IEntityTypeConfiguration<CreditLine>
    {
        public void Configure(EntityTypeBuilder<CreditLine> builder)
        {
            builder.ToTable("CreditLines");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(
                    id => id.Value,
                    value => CreditLineId.From(value))
                .ValueGeneratedNever();

            builder.Property(x => x.Status)
                .HasConversion(
                    st => CreditLineStatusConvertor.ToString(st),
                    value => CreditLineStatusConvertor.FromString(value)
                )
                .HasMaxLength(20)
                .IsRequired();

            builder.OwnsOne(c => c.CreditLimit, money =>
            {
                money.Property(m => m.Amount)
                    .HasColumnName("CreditLimit_Amount")
                    .HasPrecision(18, 2);
                money.Property(m => m.Currency)
                    .HasColumnName("CreditLimit_Currency")
                    .HasMaxLength(3);
            });

            // ─── Money ۲: ReservedCredit ────────────────────────────
            builder.OwnsOne(c => c.ReservedCredit, money =>
            {
                money.Property(m => m.Amount)
                    .HasColumnName("ReservedCredit_Amount")
                    .HasPrecision(18, 2);
                money.Property(m => m.Currency)
                    .HasColumnName("ReservedCredit_Currency")
                    .HasMaxLength(3);
            });

            // ─── Money ۳: UsedCredit ────────────────────────────────
            builder.OwnsOne(c => c.UsedCredit, money =>
            {
                money.Property(m => m.Amount)
                    .HasColumnName("UsedCredit_Amount")
                    .HasPrecision(18, 2);
                money.Property(m => m.Currency)
                    .HasColumnName("UsedCredit_Currency")
                    .HasMaxLength(3);
            });
            builder.OwnsMany(c => c.ActiveReservations, reservation =>
            {
                reservation.ToTable("ActiveReservations");

                // کلید مصنوعی (چون ActiveReservation هویت مستقل ندارد)
                reservation.WithOwner()
                    .HasForeignKey("CreditLineId");

                reservation.Property<long>("Id")
                    .ValueGeneratedOnAdd();

                reservation.HasKey("Id");

                reservation.Property(r => r.OrderId)
                    .IsRequired();

                reservation.Property(r => r.ReservedAt)
                    .IsRequired();

                // Money داخل ActiveReservation
                reservation.OwnsOne(r => r.Amount, money =>
                {
                    money.Property(m => m.Amount)
                        .HasColumnName("Amount")
                        .HasPrecision(18, 2);

                    money.Property(m => m.Currency)
                        .HasColumnName("Currency")
                        .HasMaxLength(3);
                });
            });

            // AvailableCredit محاسباتی است و نباید map شود
            builder.Ignore(c => c.AvailableCredit);

            // _activeReservations فیلد خصوصی است — از طریق ActiveReservations map می‌شود
            builder.Metadata
                .FindNavigation(nameof(CreditLine.ActiveReservations))!
                .SetPropertyAccessMode(PropertyAccessMode.Field);
        }


    }

    public static class CreditLineStatusConvertor
    {
        public static string ToString(CreditLineStatus st) => st switch
        {
            CreditLineStatus.Active => "Active",
            CreditLineStatus.Suspended => "Suspended",
            CreditLineStatus.Closed => "Closed",
            _ => throw new ArgumentOutOfRangeException(nameof(st))
        };

        public static CreditLineStatus FromString(string value) => value switch
        {
            "Active" => CreditLineStatus.Active,
            "Suspended" => CreditLineStatus.Suspended,
            "Closed" => CreditLineStatus.Closed,
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }
}