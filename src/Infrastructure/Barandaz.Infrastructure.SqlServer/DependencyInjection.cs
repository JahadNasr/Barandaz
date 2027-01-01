using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.IRepositories;
using Barandaz.Domian.IRepositories;
using Barandaz.Infrastructure.SqlServer.Broker;
using Barandaz.Infrastructure.SqlServer.BrokerCredit;
using Barandaz.Infrastructure.SqlServer.Category;
using Barandaz.Infrastructure.SqlServer.Customer;
using Barandaz.Infrastructure.SqlServer.OfferingAttachment;
using Barandaz.Infrastructure.SqlServer.Offerings;
using Barandaz.Infrastructure.SqlServer.Product;
using Barandaz.Infrastructure.SqlServer.Shared;
using Barandaz.Infrastructure.SqlServer.Transactions;
using Barandaz.Infrastructure.SqlServer.Users;
using Barandaz.Infrastructure.SqlServer.Wallet;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Barandaz.Infrastructure.SqlServer
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddSqlServerInfrastructure(this IServiceCollection services , IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("connection string not found");

            services.AddDbContext<BarandazDbContext>(opt =>
                opt.UseSqlServer(connectionString, sql =>
                {
                    sql.MigrationsAssembly(typeof(BarandazDbContext).Assembly.FullName);
                    // تاب‌آوری در برابر خطاهای موقت اتصال به SQL Server
                    // (پیام «transient failure» که قبلاً دیدید همین را پیشنهاد می‌داد)
                    sql.EnableRetryOnFailure(
                        maxRetryCount: 6,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorNumbersToAdd: null);
                })
            );
            services.AddTransient<IUserRepository, UserRepository>();
            services.AddTransient<ICustomerRepository, CustomerRepository>();
            services.AddTransient<IBrokerRepository, BrokerRepository>();
            services.AddTransient<IOfferingRepository, OfferingRepository>();
            services.AddTransient<ITransactionRepository, TransactionRepository>();
            services.AddTransient<ICategoryRepository, CategoryRepository>();
            services.AddTransient<IProductRepository, ProductRepository>();
            services.AddTransient<IWalletRepository, WalletRepository>();
            services.AddTransient<IBrokerCreditRepositpory, BrokerCreditRepository>();
            services.AddTransient<IUnitOfWork, UnitOfWork>();
            services.AddTransient<IOfferingAttachmentRepository, OfferingAttachmentRepository>();
            services.AddTransient<Application.Contract.Persistence.ITransactionsReadDbContext, Shared.TransactionsReadDbContext>();

            return services;
        }
    }
}
