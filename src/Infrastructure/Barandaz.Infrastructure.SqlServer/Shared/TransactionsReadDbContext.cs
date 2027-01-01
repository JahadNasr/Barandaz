using Barandaz.Application.Contract.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Barandaz.Infrastructure.SqlServer.Shared
{
    /// <summary>
    /// پیاده‌سازی فقط‌خواندنی کوئری‌های جریان خرید — از همان BarandazDbContext تغذیه می‌شود.
    /// </summary>
    public class TransactionsReadDbContext : ITransactionsReadDbContext
    {
        private readonly BarandazDbContext _context;
        public TransactionsReadDbContext(BarandazDbContext context) => _context = context;

        public IQueryable<Domian.Transactions.Transaction> Transactions => _context.Transactions.AsNoTracking();
        public IQueryable<Domian.Offering.Offering> Offerings => _context.Offerings.AsNoTracking();
        public IQueryable<Domian.Customer.Customer> Customers => _context.Customers.AsNoTracking();
    }
}
