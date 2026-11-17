using Barandaz.Application.JwtService;
using Barandaz.Application.SmsService;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using System.Reflection;
using Barandaz.Application.FileService;

namespace Barandaz.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAplicationLayer(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var assembly = Assembly.GetExecutingAssembly();

            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(assembly));

            services.AddTransient<IJwtService, JwtService.JwtService>();
            services.AddTransient<IFileService, FileService.LocalFileStorageService>();

            services.AddValidatorsFromAssembly(assembly);

            services.Configure<ParsGreenOptions>(
                configuration.GetSection("ParsGreen"));

            services.AddHttpClient<
                IParsGreenSmsService,
                ParsGreenSmsService>();

            return services;
        }
    }
}