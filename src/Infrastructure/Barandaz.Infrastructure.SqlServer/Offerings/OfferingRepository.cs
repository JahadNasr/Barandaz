using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Domian.Offering;
using Barandaz.Infrastructure.SqlServer.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.SqlServer.Offerings
{
    public sealed class OfferingRepository : IOfferingRepository
    {
        private readonly BarandazDbContext _context;

        public OfferingRepository(BarandazDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Offering entity, CancellationToken ct = default)
        {
            await _context.Offerings.AddAsync(entity, ct);
        }

        public async Task<Offering?> GetByIdAsync(long id, CancellationToken ct = default)
        {
            return await _context.Offerings
                .FirstOrDefaultAsync(x => x.Id.Value == id, ct);
        }

        public async Task<IReadOnlyList<Offering>> GetByBrokerIdAsync(long brokerId, CancellationToken ct = default)
        {
            return await _context.Offerings
                .Where(x => x.SupplierBrokerId.Value == brokerId)
                .ToListAsync(ct);
        }

        public void Update(Offering entity)
        {
            _context.Offerings.Update(entity);
        }

        public async Task UpdateAsync(Offering offering, CancellationToken cancellationToken = default)
        {
            _context.Offerings.Update(offering);
            await Task.CompletedTask;
        }

        public void Remove(Offering entity)
        {
            _context.Offerings.Remove(entity);
        }

        public async Task<bool> ExistsAsync(long brokerId, int productId, CancellationToken ct = default)
        {
            return await _context.Offerings.AnyAsync(c => c.SupplierBrokerId.Value == brokerId && c.ProductType.ProductId == productId, ct);
        }
    }
}
