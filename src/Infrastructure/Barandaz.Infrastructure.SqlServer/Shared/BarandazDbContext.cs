using Barandaz.Application.Contract.Persistence;
using Barandaz.Domian.Offering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.SqlServer.Shared
{
    public sealed class BarandazDbContext : DbContext, IApplicationDbContext
    {
        public BarandazDbContext(DbContextOptions<BarandazDbContext> options) : base(options) { }

        public DbSet<Offering> Offerings => Set<Offering>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           modelBuilder.ApplyConfigurationsFromAssembly(typeof(BarandazDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }

        // فعلاً SaveChangesAsync معمولی، بعداً اینجا را برای Outbox اورراید می‌کنیم
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // در آینده: اینجا متد SaveDomainEvents() را صدا خواهیم زد
            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
