using Barandaz.Domian.Category;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.SqlServer.Shared.EntitiesConfiguations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(
                    id => id.Value,
                    value => CategoryId.From(value))
                .ValueGeneratedNever();

            builder.Property(x => x.ParentId)
                .HasConversion(
                    id => id!.Value,                        
                    value => CategoryId.From(value))     
                .IsRequired(false);                        

            builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(1000);
            builder.Property(x => x.IsActive).IsRequired();
            builder.Property(x => x.CreatedAt).IsRequired();

            builder.HasOne(c => c.Parent)                   
                   .WithMany(c => c.Children)              
                   .HasForeignKey(c => c.ParentId)          
                   .IsRequired(false)                      
                   .OnDelete(DeleteBehavior.Restrict);  

            builder.Metadata
                .FindNavigation(nameof(Category.Children))!
                .SetPropertyAccessMode(PropertyAccessMode.Field);

            builder.HasIndex(x => x.ParentId);
        }
    }
}
