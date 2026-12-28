using Barandaz.Application.Contract;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.Caching.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddCachingInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {

            

            return services;
        }
    }
}
