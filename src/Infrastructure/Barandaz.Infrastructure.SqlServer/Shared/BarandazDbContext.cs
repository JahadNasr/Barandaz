using Barandaz.Application.Contract.Persistence;
using Barandaz.Domian.Broker;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Offering;
using Barandaz.Domian.User;
using Barandaz.Domian.Validity.Barandaz.Domian.Broker_Credit;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Barandaz.Infrastructure.SqlServer.Shared
{
    public sealed class BarandazDbContext : DbContext, IApplicationDbContext
    {
        private readonly IMediator _mediator;


        public BarandazDbContext(
            DbContextOptions<BarandazDbContext> options,
            IMediator? mediator = null)
            : base(options)
        {
            _mediator = mediator;
        }

        public DbSet<Offering> Offerings => Set<Offering>();
        public DbSet<Broker_Credit> BrokerCredits => Set<Broker_Credit>();
        public DbSet<Domian.Offering.OfferingAttachment> OfferingAttachments => Set<Domian.Offering.OfferingAttachment>();

        public DbSet<User> Users => Set<User>();

        public DbSet<Barandaz.Domian.Customer.Customer> Customers
            => Set<Barandaz.Domian.Customer.Customer>();

        public DbSet<Domian.Broker.Broker> Brokers
            => Set<Domian.Broker.Broker>();

        public DbSet<Domian.Category.Category> Categories
            => Set<Domian.Category.Category>();

        public DbSet<Domian.Product.Product> Products
            => Set<Domian.Product.Product>();

        public DbSet<Domian.Wallet.Wallet> Wallets
            => Set<Domian.Wallet.Wallet>();

        public DbSet<Domian.Transactions.Transaction> Transactions
            => Set<Domian.Transactions.Transaction>();

        public DbSet<Domian.Locations.Province> Provinces
            => Set<Domian.Locations.Province>();

        public DbSet<Domian.Locations.City> Cities
            => Set<Domian.Locations.City>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(BarandazDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }

        public override async Task<int> SaveChangesAsync(
    CancellationToken cancellationToken = default)
        {
            var domainEvents = ChangeTracker
                .Entries<IHasDomainEvents>()
                .SelectMany(x => x.Entity.DomainEvents)
                .ToList();

            if (_mediator is not null)
            {
                foreach (var domainEvent in domainEvents)
                {
                    await _mediator.Publish(
                        domainEvent,
                        cancellationToken);
                }

                foreach (var entry in ChangeTracker.Entries<IHasDomainEvents>())
                {
                    entry.Entity.ClearDomainEvents();
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}