using Barandaz.API.Extensions;
using Barandaz.Infrastructure.SqlServer.Shared;
using Microsoft.EntityFrameworkCore;
using Barandaz.Application;
using Barandaz.Infrastructure.Caching.DependencyInjection;
using Barandaz.Infrastructure.SimpleDateTime.DependencyInjection;
using Barandaz.Infrastructure.SnowflakeIdGenerators.DependencyInjection;
using Barandaz.Infrastructure.SqlServer;
using Barandaz.Infrastructure.SqlServer.Shared;
using Microsoft.EntityFrameworkCore;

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

/* ==================================================================
   مایگریشن خودکار دیتابیس هنگام استارتاپ (طبق سند پروژه)
   اگر اتصال به SQL Server برقرار نشود، برنامه با پیام فارسی واضح
   متوقف می‌شود تا مشکل از همان ابتدا مشخص باشد — نه خطای مبهم ۵۰۰
   در وسط کار روی هر درخواست.
   ================================================================== */
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BarandazDbContext>();
    try
    {
        db.Database.Migrate();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("✓ اتصال به دیتابیس برقرار و مایگریشن‌ها اعمال شدند.");
        Console.ResetColor();

        // ثبت داده تستی (فقط اگر دیتابیس خالی باشد)
        await Barandaz.API.DbSeeder.SeedAsync(scope.ServiceProvider);
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("════════════════════════════════════════════════════════");
        Console.WriteLine("✗ اتصال به SQL Server برقرار نشد — برنامه اجرا نمی‌شود.");
        Console.WriteLine($"  خطا: {ex.Message}");
        var inner = ex.InnerException;
        var depth = 0;
        while (inner is not null && depth < 3)
        {
            Console.WriteLine($"  علت: {inner.Message}");
            inner = inner.InnerException;
            depth++;
        }
        Console.WriteLine();
        Console.WriteLine("راهنمای رفع مشکل:");
        Console.WriteLine("  ۱) رشته اتصال را در appsettings.json بررسی کنید (Server / User Id / Password).");
        Console.WriteLine("  ۲) آیا SQL Server در حال اجراست؟ (Services → SQL Server (MSSQLServer))");
        Console.WriteLine("  ۳) اگر نمونه نام‌دار (مثل SQLEXPRESS) دارید، سرویس SQL Server Browser هم باید روشن باشد.");
        Console.WriteLine("  ۴) نام کاربر sa با instance اشتباه نشود: sa نام کاربر است نه نام instance.");
        Console.WriteLine("════════════════════════════════════════════════════════");
        Console.ResetColor();
        throw; // شروع برنامه بدون دیتابیس بلامعناست؛ با خطای واضح متوقف می‌شود
    }
}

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
