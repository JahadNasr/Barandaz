using Barandaz.Application.SmsService;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

namespace Barandaz.API
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApiServices(this IServiceCollection services , IConfiguration configuration)
        {
            services.AddControllers();
            var jwtKey = configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("Key not found");


            byte[] key = Encoding.UTF8.GetBytes(configuration["Jwt:Key"] ?? "");


            services.AddAuthentication(x =>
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
                        ValidIssuer = configuration["Jwt:Issuer"],
                        ValidateIssuer = true,
                        ValidAudience = configuration["Jwt:Audience"],
                        ValidateAudience = true,
                        ValidateLifetime = true
                    };
                });


            services.AddCors(options =>
            {
                options.AddPolicy("Frontend", policy =>
                {
                    policy
                        .WithOrigins("https://nasragrimarket.ir", "http://localhost:5174")
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });


            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen( c =>
            {
                c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                    Description = "Enter jwt token" ,
                    Name = "Authorization" , 
                    Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http , 
                    Scheme = "bearer" , 
                    BearerFormat = "JWT"
                });
                c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme ,
                            Id = "Bearer"
                        }
                    } ,
                    Array.Empty<string>()
                    }
                });
            }
                    
            );

            return services;

        }
    }
}
