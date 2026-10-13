using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.DTO.Broker;
using Barandaz.Domian.Broker;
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

        public async Task<Offering?> GetByIdAsync(OfferingId id, CancellationToken ct = default)
        {
            return await _context.Offerings
                .FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task<IReadOnlyList<Offering>> GetByBrokerIdAsync(BrokerId brokerId, CancellationToken ct = default)
        {
            return await _context.Offerings
                .Where(x => x.SupplierBrokerId == brokerId)
                .ToListAsync(ct);
        }
        public async Task<ICollection<OfferingRequestDto>> GetBrokerOfferingRequestsAsync(BrokerId brokerId, CancellationToken ct = default)
        {
            return await _context.Offerings
                .AsNoTracking()
                .Where(x => x.SupplierBrokerId == brokerId && x.Status == OfferingStatus.Draft)
                .Select(y => new OfferingRequestDto
                {
                    OfferingId = y.Id.Value,
                    ProductId = y.ProductId.Value,
                    SupplierId = y.SupplierId.Value,
                    ProductName = y.ProductType.Name,
                    TotalWeight = y.TotalWeight.Value,
                    UnitOfMeasure = y.TotalWeight.Unit , 
                    BasePrice = y.BasePrice.Amount
                })
                .ToListAsync();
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
