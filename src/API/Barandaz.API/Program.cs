using Barandaz.API.Extensions;
using Barandaz.Infrastructure.SqlServer.Shared;
using Microsoft.EntityFrameworkCore;
using Barandaz.Application;
using Barandaz.Infrastructure.Caching.DependencyInjection;
using Barandaz.Infrastructure.SimpleDateTime.DependencyInjection;
using Barandaz.Infrastructure.SnowflakeIdGenerators.DependencyInjection;
using Barandaz.Infrastructure.SqlServer;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddAplicationLayer(builder.Configuration)
    .AddSqlServerInfrastructure(builder.Configuration)
    .RegisterSnowflakeIdGeneratorService(1)
    .RegisterDateTimeProvider()
    .AddWebApiServices(builder.Configuration);

var app = builder.Build();

/*
 * اعمال خودکار مایگریشن‌ها هنگام راه‌اندازی —
 * بدون این، جداول جدید (معاملات، استان/شهر، فیلدهای حقوقی و انقضای OTP)
 * ساخته نمی‌شوند و درخواست‌ها با خطا مواجه می‌شوند.
 */
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BarandazDbContext>();
    db.Database.Migrate();
}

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