using Barandaz.Domian.Offering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.SqlServer.Offerings
{
    public sealed class OfferingConfiguration : IEntityTypeConfiguration<Offering>
    {
        public void Configure(EntityTypeBuilder<Offering> builder)
        {
            builder.ToTable("Offerings");

            builder.HasKey(x => x.Id);


            builder.Property(x => x.Id)
      .ValueGeneratedNever();

            // -------- Main Info --------
            builder.Property(x => x.SupplierId)
                .IsRequired();

            builder.Property(x => x.SupplierBrokerId);

            builder.Property(x => x.PackagingTypeId)
                .IsRequired();

            // -------- ProductType (Owned) --------
            builder.OwnsOne(x => x.ProductType, productType =>
            {
                productType.Property(x => x.ProductId)
                    .HasColumnName("ProductId")
                    .IsRequired();

                productType.Property(x => x.Name)
                    .HasColumnName("ProductName")
                    .HasMaxLength(200)
                    .IsRequired();

                productType.Property(x => x.HSCode)
                    .HasColumnName("ProductHSCode")
                    .HasMaxLength(50);
            });

            // -------- QualityGrade (Owned) --------
            builder.OwnsOne(x => x.QualityGrade, qualityGrade =>
            {
                qualityGrade.Property(x => x.StandardId)
                    .HasColumnName("QualityStandardId")
                    .IsRequired();

                qualityGrade.Property(x => x.GradeName)
                    .HasColumnName("QualityGradeName")
                    .HasMaxLength(200)
                    .IsRequired();
            });

            // -------- Weight fields (Owned) --------
            builder.OwnsOne(x => x.TotalWeight, weight =>
            {
                weight.Property(x => x.Value)
                    .HasColumnName("TotalWeightValue")
                    .HasPrecision(18, 3)
                    .IsRequired();

                weight.Property(x => x.Unit)
                    .HasColumnName("TotalWeightUnit")
                    .HasMaxLength(20)
                    .IsRequired();
            });

            builder.OwnsOne(x => x.SoldWeight, weight =>
            {
                weight.Property(x => x.Value)
                    .HasColumnName("SoldWeightValue")
                    .HasPrecision(18, 3)
                    .IsRequired();

                weight.Property(x => x.Unit)
                    .HasColumnName("SoldWeightUnit")
                    .HasMaxLength(20)
                    .IsRequired();
            });

            builder.OwnsOne(x => x.ReservedWeight, weight =>
            {
                weight.Property(x => x.Value)
                    .HasColumnName("ReservedWeightValue")
                    .HasPrecision(18, 3)
                    .IsRequired();

                weight.Property(x => x.Unit)
                    .HasColumnName("ReservedWeightUnit")
                    .HasMaxLength(20)
                    .IsRequired();
            });

            builder.OwnsOne(x => x.MinimumOrderWeight, weight =>
            {
                weight.Property(x => x.Value)
                    .HasColumnName("MinimumOrderWeightValue")
                    .HasPrecision(18, 3)
                    .IsRequired();

                weight.Property(x => x.Unit)
                    .HasColumnName("MinimumOrderWeightUnit")
                    .HasMaxLength(20)
                    .IsRequired();
            });

            // -------- Money (Owned) --------
            builder.OwnsOne(x => x.BasePrice, money =>
            {
                money.Property(x => x.Amount)
                    .HasColumnName("BasePriceAmount")
                    .HasPrecision(18, 2)
                    .IsRequired();

                money.Property(x => x.Currency)
                    .HasColumnName("BasePriceCurrency")
                    .HasMaxLength(10)
                    .IsRequired();
            });

            // -------- Date / Time --------
            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.ExpiryDate);

            builder.Property(x => x.DeliveryTimeInDays)
                .IsRequired();

            builder.Property(x => x.BrokerApprovedAt);

            // -------- Optional Text fields --------
            builder.Property(x => x.Description)
                .HasMaxLength(2000);

            builder.Property(x => x.InternalNotes)
                .HasMaxLength(2000);

            builder.Property(x => x.ImageUrl)
                .HasMaxLength(500);

            builder.Property(x => x.SourceReferenceId)
                .HasMaxLength(100);

            builder.Property(x => x.TransportType)
                .HasMaxLength(100);

            // -------- Enums --------
            builder.Property(x => x.SupplyChannel)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.Status)
                .HasConversion<int>()
                .IsRequired();

            // -------- Flags --------
            builder.Property(x => x.IsDeleted)
                .IsRequired();

            // -------- Ignore computed/domain-only members --------
            builder.Ignore(x => x.AvailableWeight);


            // -------- Soft Delete Filter --------
            builder.HasQueryFilter(x => !x.IsDeleted);

            // -------- Indexes --------
            builder.HasIndex(x => x.SupplierId);

            builder.HasIndex(x => x.SupplierBrokerId);

            builder.HasIndex(x => x.Status);

            builder.HasIndex(x => x.CreatedAt);
        }
    }
}
