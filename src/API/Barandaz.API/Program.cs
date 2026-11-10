using Barandaz.API.Extensions;
using Barandaz.Application;
using Barandaz.Infrastructure.Caching.DependencyInjection;
using Barandaz.Infrastructure.SimpleDateTime.DependencyInjection;
using Barandaz.Infrastructure.SnowflakeIdGenerators.DependencyInjection;
using Barandaz.Infrastructure.SqlServer;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddAplicationLayer(builder.Configuration)
    .AddSqlServerInfrastructure(builder.Configuration)
    .AddCachingInfrastructure(builder.Configuration)
    .RegisterSnowflakeIdGeneratorService(1)
    .RegisterDateTimeProvider()
    .AddWebApiServices(builder.Configuration);

var app = builder.Build();

app.UseMiddleware<Barandaz.API.Framework.GlobalExceptionHandlerMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Barandaz API v1");
    });
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("Frontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();