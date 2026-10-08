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
