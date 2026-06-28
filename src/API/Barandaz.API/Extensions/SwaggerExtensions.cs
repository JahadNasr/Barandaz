using Microsoft.OpenApi.Models;

namespace Barandaz.API.Extensions
{
    public static class SwaggerExtensions
    {
        public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
        {
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Barandaz Web API",
                    Version = "v1",
                    Description = "REST API for Barandaz Auction System"
                });
            });

            return services;
        }

        public static WebApplication UseSwaggerDocumentation(this WebApplication app)
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Barandaz Web API v1");
                options.RoutePrefix = string.Empty;
            });

            return app;
        }
    }
}
