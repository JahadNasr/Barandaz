using Barandaz.Domian.Customer;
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
    public class ProductConfiguration : IEntityTypeConfiguration<Domian.Product.Product>
    {
        public void Configure(EntityTypeBuilder<Domian.Product.Product> builder)
        {
            builder.ToTable("Products");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(
                    id => id.Value,
                    value => ProductId.From(value))
                .ValueGeneratedNever();

            builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Description).IsRequired().HasMaxLength(750);

            builder.Property(x => x.UnitOfMeasure)
                .HasConversion(
                    st => ProductUnitOfMeasureConvertor.ToString(st),
                    value => ProductUnitOfMeasureConvertor.FromString(value)
                )
                .HasMaxLength(20)
                .IsRequired();

            builder.HasOne<Offering>()
                .WithOne()
                .HasForeignKey<Offering>(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.CategoryId)
                .IsRequired();

            builder.HasOne(x => x.Category)
                .WithMany()
                .HasForeignKey(x => x.CategoryId)  
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public static class ProductUnitOfMeasureConvertor
    {
        public static string ToString(ProductUnitOfMeasure st) => st switch
        {
            ProductUnitOfMeasure.Ton => "Ton",
            ProductUnitOfMeasure.Kilogram => "Kilogram",
            ProductUnitOfMeasure.Item => "Item",
            _ => throw new ArgumentOutOfRangeException(nameof(st))
        };

        public static ProductUnitOfMeasure FromString(string value) => value switch
        {
            "Ton" => ProductUnitOfMeasure.Ton,
            "Kilogram" => ProductUnitOfMeasure.Kilogram,
            "Item" => ProductUnitOfMeasure.Item,
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }
}
