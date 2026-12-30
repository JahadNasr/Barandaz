using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.DTO.Transactions;
using Barandaz.Domian.Broker;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Offering;
using Barandaz.Domian.Transactions;
using Barandaz.Infrastructure.SqlServer.Shared;
using Microsoft.EntityFrameworkCore;

namespace Barandaz.Infrastructure.SqlServer.Transactions
{
    /// <summary>
    /// پیاده‌سازی واقعی مخزن معاملات — قبلاً NotImplementedException بود
    /// و هیچ جدولی برای معاملات وجود نداشت.
    /// </summary>
    public sealed class TransactionRepository : ITransactionRepository
    {
        private readonly BarandazDbContext _context;

        public TransactionRepository(BarandazDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(
            Transaction transaction,
            CancellationToken cancellationToken = default)
        {
            await _context.Transactions.AddAsync(transaction, cancellationToken);
        }

        public Task<Transaction?> GetByIdAsync(
            TransactionId id,
            CancellationToken cancellationToken = default)
        {
            return _context.Transactions
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task<List<PurchaseRequestDto>> GetByBrokerIdAsync(
            BrokerId brokerId,
            CancellationToken cancellationToken = default)
        {
            var transactions = await _context.Transactions
                .AsNoTracking()
                .Where(x => x.BrokerId == brokerId.Value)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(cancellationToken);

            return await ProjectAsync(transactions, cancellationToken);
        }

        public async Task<List<PurchaseRequestDto>> GetByBuyerIdAsync(
            CustomerId buyerId,
            CancellationToken cancellationToken = default)
        {
            var transactions = await _context.Transactions
                .AsNoTracking()
                .Where(x => x.BuyerId == buyerId.Value)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(cancellationToken);

            return await ProjectAsync(transactions, cancellationToken);
        }

        /* ─── Helpers ────────────────────────────────────────────────── */

        private async Task<List<PurchaseRequestDto>> ProjectAsync(
            List<Transaction> transactions,
            CancellationToken ct)
        {
            if (transactions.Count == 0)
                return new List<PurchaseRequestDto>();

            var offeringIds = transactions
                .Select(x => x.OfferingId)
                .Distinct()
                .ToList();

            var buyerIds = transactions
                .Select(x => x.BuyerId)
                .Distinct()
                .ToList();

            var supplierIds = transactions
                .Select(x => x.SellerId)
                .Distinct()
                .ToList();

            var offeringIdObjs = offeringIds
                .Select(OfferingId.From)
                .ToList();

            var customerIdObjs = buyerIds
                .Concat(supplierIds)
                .Distinct()
                .Select(CustomerId.From)
                .ToList();

            var offerings = await _context.Offerings
                .AsNoTracking()
                .Where(o => offeringIdObjs.Contains(o.Id))
                .ToListAsync(ct);

            var customers = await _context.Customers
                .AsNoTracking()
                .Where(c => customerIdObjs.Contains(c.Id))
                .ToListAsync(ct);

            var result = new List<PurchaseRequestDto>(transactions.Count);

            foreach (var t in transactions)
            {
                var offering = offerings.FirstOrDefault(o => o.Id.Value == t.OfferingId);

                var buyer = customers.FirstOrDefault(c => c.Id.Value == t.BuyerId);
                var supplier = customers.FirstOrDefault(c => c.Id.Value == t.SellerId);

                result.Add(new PurchaseRequestDto
                {
                    Id = t.Id.Value.ToString(),
                    OfferingId = t.OfferingId.ToString(),
                    ProductName = offering?.ProductType.Name,
                    SupplierName = supplier is null
                        ? null
                        : $"{supplier.Name} {supplier.LastName}".Trim(),
                    BuyerName = buyer is null
                        ? null
                        : $"{buyer.Name} {buyer.LastName}".Trim(),
                    Quantity = t.Quantity,
                    UnitPrice = t.UnitPrice.Amount,
                    TotalAmount = t.TotalAmount.Amount,
                    Status = t.Status.ToString(),
                    TrackingCode = t.TrackingCode,
                    BrokerId = t.BrokerId?.ToString(),
                    CreatedAt = t.CreatedAt,
                });
            }

            return result;
        }
    }
}
