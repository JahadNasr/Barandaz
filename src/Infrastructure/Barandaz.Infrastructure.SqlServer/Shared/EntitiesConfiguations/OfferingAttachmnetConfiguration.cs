using Barandaz.Domian.Category;
using Barandaz.Domian.Offering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public class OfferingAttachmnetConfiguration : IEntityTypeConfiguration<Domian.Offering.OfferingAttachment>
    {
        public void Configure(EntityTypeBuilder<Domian.Offering.OfferingAttachment> builder)
        {
            builder.ToTable("offerings_attachnments");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.OfferingId)
                .HasConversion(
                    id => id.Value,
                    value => OfferingId.From(value))
                .ValueGeneratedNever();

            builder.HasOne<Offering>()
                .WithMany()
                .HasForeignKey(x => x.OfferingId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
