using Barandaz.Domian.Customer;
using Barandaz.Domian.Offering;
using Barandaz.Domian.Transactions;

namespace Barandaz.Application.Contract.Persistence
{
    /// <summary>
    /// دسترسی فقط‌خواندنی کوئری‌های جریان خرید (پیاده‌سازی در زیرساخت).
    /// </summary>
    public interface ITransactionsReadDbContext
    {
        IQueryable<Transaction> Transactions { get; }
        IQueryable<Offering> Offerings { get; }
        IQueryable<Domian.Customer.Customer> Customers { get; }
    }
}
