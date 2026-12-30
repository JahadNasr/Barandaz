using Barandaz.Infrastructure.SqlServer.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Barandaz.API.Controllers
{
    /// <summary>
    /// استان‌ها و شهرها — داده پایه برای فرم‌ها (انتخابی از دیتابیس)
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class LocationsController : ControllerBase
    {
        private readonly BarandazDbContext _context;

        public LocationsController(BarandazDbContext context)
        {
            _context = context;
        }

        [HttpGet("provinces")]
        public async Task<IActionResult> GetProvinces(CancellationToken ct)
        {
            var provinces = await _context.Provinces
                .AsNoTracking()
                .OrderBy(p => p.Id)
                .Select(p => new { p.Id, p.Name })
                .ToListAsync(ct);

            return Ok(provinces);
        }

        [HttpGet("cities")]
        public async Task<IActionResult> GetCities(
            [FromQuery] int provinceId,
            CancellationToken ct)
        {
            var cities = await _context.Cities
                .AsNoTracking()
                .Where(c => c.ProvinceId == provinceId)
                .OrderBy(c => c.Id)
                .Select(c => new { c.Id, c.ProvinceId, c.Name })
                .ToListAsync(ct);

            return Ok(cities);
        }
    }
}
