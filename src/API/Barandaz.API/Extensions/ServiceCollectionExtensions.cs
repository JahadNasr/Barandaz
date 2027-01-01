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
            services.AddCors(options =>
            {
                options.AddPolicy("Frontend", policy =>
                {
                    policy
                        .SetIsOriginAllowed(origin =>
                            // در توسعه: هر پورت لوکال (Vite ممکن است پورت عوض کند)
                            origin.StartsWith("http://localhost:") ||
                            origin.StartsWith("http://127.0.0.1:") ||
                            // در استقرار: دامنه خود سایت
                            origin.StartsWith("https://talar.barandaz.ir"))
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });
            services.AddSqlServerInfrastructure(configuration);
            services.RegisterSnowflakeIdGeneratorService(1);
            services.RegisterDateTimeProvider();
             return services;
        }
    }
}
