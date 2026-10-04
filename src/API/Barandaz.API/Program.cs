using Barandaz.API.Extensions;
using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.JwtService;
using Barandaz.Domian.IRepositories;
using Barandaz.Infrastructure.SnowflakeIdGenerators;
using Barandaz.Infrastructure.SqlServer.Broker;
using Barandaz.Infrastructure.SqlServer.Users;
using IdGen;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddWebApiServices(builder.Configuration);

byte[] key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? "");

builder.Services.AddAuthentication(x =>
{
    x.DefaultSignInScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateIssuer = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateAudience = true,
            ValidateLifetime = true
        };
    });



var epoch = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
var options = new IdGeneratorOptions
{
    IdStructure = new IdStructure(41, 10, 12),
    TimeSource = new DefaultTimeSource(epoch),
};
var idGen = new IdGenerator(generatorId: 0, options: options);


builder.Services.AddSingleton(idGen);          
builder.Services.AddTransient<IJwtService, JwtService>();
builder.Services.AddTransient<IUserRepository, UserRepository>();
builder.Services.AddTransient<IBrokerRepository, BrokerRepository>();
builder.Services.AddSingleton<IIdGenerator<long>, SnowflakeIdGenerator>();


builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(Barandaz.Application.AssemblyReference).Assembly);
});

var app = builder.Build();

app.ConfigurePipeline();

app.Run();


