using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.DTO.Board;
using Barandaz.Application.DTO.Broker;
using Barandaz.Application.DTO.Customer;
using Barandaz.Application.IRepositories;
using Barandaz.Domian.Broker;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Offering;
using Barandaz.Domian.User;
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
                .Where(x => x.SupplierBrokerId == brokerId && x.Status == OfferingStatus.PendingToBrokerApproval)
                .Select(y => new OfferingRequestDto
                {
                    OfferingId = y.Id.Value.ToString(),
                    ProductId = y.ProductId.Value.ToString(),
                    SupplierId = y.SupplierId.Value.ToString(),
                    ProductName = y.ProductType.Name,
                    TotalWeight = y.TotalWeight.Value.ToString() + " " + y.TotalWeight.Unit,
                    UnitOfMeasure = y.TotalWeight.Unit,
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

        public async Task<List<CustomerOfferingDto>> GetOfferingsByIdAsync(CustomerId customerId, CancellationToken ct)
        {
            return await _context.Offerings
                .AsNoTracking()
                .Where(x => x.SupplierId == customerId)
                .Select(x => new CustomerOfferingDto
                {
                    Id = x.Id.Value.ToString(),
                    ProductName = x.ProductType.Name,
                    amount = x.TotalWeight.Value + " " + x.TotalWeight.Unit,
                    Price = x.BasePrice.Amount,
                    createDate = x.CreatedAt,
                    status = x.Status,
                    SupplierBrokerId = x.SupplierBrokerId != null
                    ? x.SupplierBrokerId.Value.ToString()
                    : null
                })
                .ToListAsync();
        }

        public async Task<List<CustomerOfferingDto>> GetActiveOfferingsByIdAsync(CustomerId customerId, CancellationToken ct)
        {
            return await _context.Offerings
               .AsNoTracking()
               .Where(x =>
                    x.SupplierId == customerId &&
                    (
                        x.Status == OfferingStatus.Available ||
                        x.Status == OfferingStatus.PartiallyReserved
                    )).Select(y => new CustomerOfferingDto
                    {
                        ProductName = y.ProductType.Name,
                        amount = y.TotalWeight.Value + " " + y.TotalWeight.Unit,
                        createDate = y.CreatedAt,
                        status = y.Status,
                        Price = y.BasePrice.Amount
                    })
               .ToListAsync();
        }

        public async Task<List<CustomerModificationRequirementOfferingsDto>> GetModificationRequirementOfferingsByIdAsync(CustomerId customerId, CancellationToken ct)
        {
            return await _context.Offerings
               .AsNoTracking()
               .Where(x => x.SupplierId == customerId && x.Status == OfferingStatus.ModificationRquirement)
               .Select(y => new CustomerModificationRequirementOfferingsDto
               {
                   BrokerId = y.SupplierBrokerId.Value.ToString(),
                   OfferingId = y.Id.Value.ToString(),
                   ProductName = y.ProductType.Name,
                   amount = y.TotalWeight.Value + " " + y.TotalWeight.Unit,
                   createDate = y.CreatedAt,
                   status = y.Status,
                   Message = y.ModificationMessage ?? ""
               })
               .ToListAsync();
        }

        public async Task<int> CountOfBrokersActiveOfferings(BrokerId brokerId, CancellationToken cancellationToken = default)
            => await _context.Offerings.CountAsync(x => x.SupplierBrokerId == brokerId &&
            (x.Status == OfferingStatus.Available ||
            x.Status == OfferingStatus.FullyReserved ||
            x.Status == OfferingStatus.PartiallyReserved ||
            x.Status == OfferingStatus.ApprovedByBroker ||
            x.Status == OfferingStatus.ReadyForBoard
            ));

        public async Task<List<BrokerOfferingDto>> GetBrokerOfferings(BrokerId brokerId, CancellationToken ct)
        {
            return await _context.Offerings
                .AsNoTracking()
                .Where(x => x.SupplierBrokerId == brokerId && x.Status != OfferingStatus.Draft && x.Status != OfferingStatus.PendingToBrokerApproval)
                .Select(x => new BrokerOfferingDto
                {
                    Id = x.Id.Value.ToString(),
                    Product = x.ProductType.Name,
                    UnitPrice = x.BasePrice.Amount,
                    Quantity = x.TotalWeight.Value.ToString() + " " + x.TotalWeight.Unit,
                    Status = x.Status,
                    CustomerID = x.SupplierId.Value.ToString()
                }).ToListAsync();
        }

        public async Task<List<BoardOfferingDto>> GetBoardOfferings(CancellationToken ct) =>
            await _context.Offerings
            .AsNoTracking()
            .Where(x => x.Status == OfferingStatus.Available || x.Status == OfferingStatus.PartiallyReserved)
            .Select(x => new BoardOfferingDto
            {
                BasePrice = x.BasePrice.Amount,
                CreationDate = x.CreatedAt,
                ProductName = x.ProductType.Name,
                Status = x.Status,
                TotalWeight = x.TotalWeight.Value,
                SupplierName = _context.Customers.Where(y => y.Id == x.SupplierId)
                .Select(z => z.Name + z.LastName).SingleOrDefault(),
                Id = x.Id.Value.ToString(),
                Unit = x.TotalWeight.Unit
            }).ToListAsync(ct);
    }
}
