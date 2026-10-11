using Barandaz.Domian.Category;
using Barandaz.Domian.CreditLine;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Customer.Events;
using Barandaz.Domian.EscrowAccount;
using Barandaz.Domian.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Domian.Customer.Customer>
    {
        public void Configure(EntityTypeBuilder<Domian.Customer.Customer> builder)
        {
            builder.ToTable("Customers");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(
                    id => id.Value,
                    value => CustomerId.From(value))
                .ValueGeneratedNever();

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(x => x.LastName)
                .IsRequired()
                .HasMaxLength(20);

            builder.OwnsOne(x => x.NationalCode, n =>
            {
                n.Property(v => v.Value).HasColumnName("NationalCode");
            });

            builder.OwnsOne(x => x.Email, n =>
            {
                n.Property(v => v.Value).HasColumnName("Email");
            });

            builder.OwnsOne(x => x.BankAccount, n =>
            {
                n.Property(v => v.ShebaNumber).HasColumnName("ShebaNumber").IsRequired(false);
                n.Property(v => v.CardNumber).HasColumnName("CardNumber").IsRequired(false);
                n.Property(v => v.AccountHolderName).HasColumnName("AccountHolderName").IsRequired(false);
            });

            builder.Property(x => x.Role)
                .HasConversion(
                    role => CustomerRoleConvertor.ToString(role),
                    value => CustomerRoleConvertor.FromString(value)
                )
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(x => x.UserId)
                .HasConversion(
                    id => id.Value,
                    value => UserId.From(value)
                )
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(x => x.Status)
                .HasConversion(
                    st => CustomerStatusConvertor.ToString(st),
                    value => CustomerStatusConvertor.FromString(value)
                )
                .HasMaxLength(20)
                .IsRequired();

            builder.HasMany<Domian.Offering.Offering>()
                .WithOne()
                .HasForeignKey(x => x.SupplierId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne<CreditLine>()
                .WithOne()
                .HasForeignKey<CreditLine>(x => x.BuyerId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne<EscrowAccount>()
                .WithOne()
                .HasForeignKey<EscrowAccount>(x => x.BuyerId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne<EscrowAccount>()
                .WithOne()
                .HasForeignKey<EscrowAccount>(x => x.SellerId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }

    public static class CustomerRoleConvertor
    {
        public static string ToString(CustomerRole role) => role switch
        {
            CustomerRole.Buyer => "Buyer",
            CustomerRole.Seller => "Seller",
            CustomerRole.Buyer_Seller => "Buyer_Seller" ,
            _ => throw new ArgumentOutOfRangeException(nameof(role))
        };

        public static CustomerRole FromString(string value) => value switch
        {
            "Buyer" => CustomerRole.Buyer,
            "Seller" => CustomerRole.Seller,
            "Buyer_Seller" => CustomerRole.Buyer_Seller,
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }

    public static class CustomerStatusConvertor
    {
        public static string ToString(CustomerStatus st) => st switch
        {
            CustomerStatus.Pending => "Pending",
            CustomerStatus.Approved => "Approved",
            CustomerStatus.Inactive => "Inactive" ,
            _ => throw new ArgumentOutOfRangeException(nameof(st))
        };

        public static CustomerStatus FromString(string value) => value switch
        {
            "Pending" => CustomerStatus.Pending,
            "Approved" => CustomerStatus.Approved,
            "Inactive" => CustomerStatus.Inactive,
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }
}
