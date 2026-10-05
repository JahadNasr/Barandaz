using Barandaz.API.Extensions;
using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.Extensions.DependencyInjection;
using Barandaz.Application.JwtService;
using Barandaz.Domian.IRepositories;
using Barandaz.Infrastructure.Caching.DependencyInjection;
using Barandaz.Infrastructure.SnowflakeIdGenerators;
using Barandaz.Infrastructure.SnowflakeIdGenerators.DependencyInjection;
using Barandaz.Infrastructure.SqlServer;
using Barandaz.Infrastructure.SimpleDateTime.DependencyInjection;
using Barandaz.Infrastructure.SqlServer.Broker;
using Barandaz.Infrastructure.SqlServer.Users;
using IdGen;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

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


