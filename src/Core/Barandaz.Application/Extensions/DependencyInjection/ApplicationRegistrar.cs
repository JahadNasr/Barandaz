using Barandaz.Application.Extensions.Behaviors.Logging;
using Barandaz.Application.Extensions.Behaviors.QueryCahing;
using Barandaz.Application.Extensions.Behaviors.UnitOfWork;
using Barandaz.Application.Extensions.Behaviors.Validation;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;


namespace Barandaz.Application.Extensions.DependencyInjection
{
    public static class ApplicationRegistrar
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var assembly = typeof(ApplicationRegistrar).Assembly;

           
         

            services.AddMediatR(c =>
            {
                c.RegisterServicesFromAssemblyContaining(typeof(ApplicationRegistrar));
                c.AddOpenBehavior(typeof(LoggingBehavior<,>));
                c.AddOpenBehavior(typeof(ValidationBehavior<,>));
                c.AddOpenBehavior(typeof(QueryCachingBehavior<,>));
                c.AddOpenBehavior(typeof(UnitOfWorkBehavior<,>));
               
            });
            services.AddValidatorsFromAssembly(typeof(ApplicationRegistrar).Assembly);
              return services;
        }
    }
}
