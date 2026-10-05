using Barandaz.Application.JwtService;
using Barandaz.Application.SmsService;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAplicationLayer(this IServiceCollection services)
        {
            var assembly = Assembly.GetExecutingAssembly();

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
            services.AddTransient<IJwtService, JwtService.JwtService>();
            services.AddTransient<ISmsService, SmsService.SmsService>();

            services.AddValidatorsFromAssembly(assembly);

            return services;
        }
    }
}
