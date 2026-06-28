using Microsoft.Extensions.DependencyInjection;
using IdGen.DependencyInjection;
using Barandaz.Infrastructure.SnowflakeIdGenerators;
using Barandaz.Application.Contract;

namespace Barandaz.Infrastructure.SnowflakeIdGenerators.DependencyInjection
{
    public static class SnowflakeIdGeneratorRegistrer
    {
        public static IServiceCollection RegisterSnowflakeIdGeneratorService(this IServiceCollection services,
                                                                             int idGeneratorId)
        {

            services.AddIdGen(idGeneratorId);
            services.AddSingleton<IIdGenerator<long>, SnowflakeIdGenerator>();
            return services;
        }
    }
}
