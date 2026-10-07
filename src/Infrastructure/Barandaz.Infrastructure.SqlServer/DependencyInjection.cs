using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.IRepositories;
using Barandaz.Domian.IRepositories;
using Barandaz.Infrastructure.SqlServer.Broker;
using Barandaz.Infrastructure.SqlServer.Customer;
using Barandaz.Infrastructure.SqlServer.Offerings;
using Barandaz.Infrastructure.SqlServer.Shared;
using Barandaz.Infrastructure.SqlServer.Supply;
using Barandaz.Infrastructure.SqlServer.Transactions;
using Barandaz.Infrastructure.SqlServer.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.SqlServer
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddSqlServerInfrastructure(this IServiceCollection services , IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("connection string not found");

            services.AddDbContext<BarandazDbContext>(opt =>
                opt.UseSqlServer(sql =>
                    sql.MigrationsAssembly(typeof(BarandazDbContext).Assembly.FullName)
                )
            );

            services.AddTransient<IUserRepository, UserRepository>();
            services.AddTransient<ICustomerRepository, CustomerRepository>();
            services.AddTransient<IBrokerRepository, BrokerRepository>();
            services.AddTransient<IOfferingRepository, OfferingRepository>();
            services.AddTransient<ITransactionRepository, TransactionRepository>();
            services.AddTransient<ISupplyRepository, SupplyRepository>();
            services.AddTransient<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}
