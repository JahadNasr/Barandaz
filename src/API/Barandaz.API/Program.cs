using Barandaz.API.Extensions;
using Barandaz.Application.Extensions.DependencyInjection;
using Barandaz.Infrastructure.Caching.DependencyInjection;
using Barandaz.Infrastructure.SnowflakeIdGenerators.DependencyInjection;
using Barandaz.Infrastructure.SqlServer;
using Barandaz.Infrastructure.SimpleDateTime.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddWebApiServices(builder.Configuration);

builder.Services
    .AddApplication()
    .AddSqlServerInfrastructure(builder.Configuration)
    .AddCachingInfrastructure(builder.Configuration)
    .RegisterSnowflakeIdGeneratorService(1)
    .RegisterDateTimeProvider()
    .AddWebApiServices(builder.Configuration);
var app = builder.Build();

app.ConfigurePipeline();

app.Run();


