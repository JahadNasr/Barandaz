using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Infrastructure.SqlServer.Offerings;
using Barandaz.Infrastructure.SqlServer.Shared;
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

namespace Barandaz.Infrastructure.SqlServer.Extensions.DependencyInjection
{
    public static class SqlRegistrer
    {
        public static IServiceCollection AddSqlServerInfrastructure(
          this IServiceCollection services,
          IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");
            }

            services.AddDbContext<BarandazDbContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IOfferingRepository, OfferingRepository>();
            services.AddScoped<ITransactionRepository, TransactionRepository>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddScoped<IApplicationDbContext>(provider =>
    provider.GetRequiredService<BarandazDbContext>());
            return services;
        }
    }

}
