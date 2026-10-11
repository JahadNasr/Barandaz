using Barandaz.Application.Contract.Persistence;
using Barandaz.Domian.Broker;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Offering;
using Barandaz.Domian.User;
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
        public DbSet<User> Users => Set<User>();
        public DbSet<Barandaz.Domian.Customer.Customer> Customers => Set<Barandaz.Domian.Customer.Customer>();
        public DbSet<Domian.Broker.Broker> Brokers => Set<Domian.Broker.Broker>();
        public DbSet<Domian.Category.Category> Categories => Set<Domian.Category.Category>();
        public DbSet<Domian.Product.Product> Products => Set<Domian.Product.Product>();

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
