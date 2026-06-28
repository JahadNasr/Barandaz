using Barandaz.Application.Contract;
using Barandaz.Application.Extensions.DependencyInjection;
using Barandaz.Infrastructure.Caching.DependencyInjection;
using Barandaz.Infrastructure.SimpleDateTime.DependencyInjection;
using Barandaz.Infrastructure.SnowflakeIdGenerators.DependencyInjection;
using Barandaz.Infrastructure.SqlServer.Extensions.DependencyInjection;
using Barandaz.Infrastructure.SqlServer.Users;
using Microsoft.AspNetCore.Mvc;

namespace Barandaz.API.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddWebApiServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddControllers();

            services.AddEndpointsApiExplorer();

            services.AddSwaggerDocumentation();

            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });
          
            services.AddApplication();

           services.AddSqlServerInfrastructure(configuration);
            services.AddCachingInfrastructure(configuration);
            services.RegisterSnowflakeIdGeneratorService(1);
            services.RegisterDateTimeProvider();
             return services;
        }
    }
}
