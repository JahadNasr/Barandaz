using Barandaz.Application.Contract;
using Microsoft.Extensions.DependencyInjection;

namespace Barandaz.Infrastructure.SimpleDateTime.DependencyInjection
{
    public static class SimpleDateTimeRegistrer
    {
        public static IServiceCollection RegisterDateTimeProvider(this IServiceCollection services)
        {
            services.AddTransient<IDateTimeProvider, DateTimeProvider>();
            return services;
        }
    }

}
