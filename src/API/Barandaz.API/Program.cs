using Barandaz.API.Extensions;
using Barandaz.Application.Extensions.DependencyInjection;
using Barandaz.Infrastructure.Caching.DependencyInjection;
using Barandaz.Infrastructure.SnowflakeIdGenerators.DependencyInjection;
using Barandaz.Infrastructure.SqlServer;
using Barandaz.Infrastructure.SimpleDateTime.DependencyInjection;
using Barandaz.Application;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddAplicationLayer()
    .AddSqlServerInfrastructure(builder.Configuration)
    .AddCachingInfrastructure(builder.Configuration)
    .RegisterSnowflakeIdGeneratorService(1)
    .RegisterDateTimeProvider()
    .AddWebApiServices(builder.Configuration);
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Barandaz API v1");
    });
}

app.ConfigurePipeline();

app.Run();


