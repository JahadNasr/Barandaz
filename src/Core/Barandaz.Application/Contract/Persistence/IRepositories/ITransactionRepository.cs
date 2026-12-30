using Barandaz.Application.DTO.Transactions;
using Barandaz.Domian.Broker;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Transactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Contract.Persistence.IRepositories
{
    public interface ITransactionRepository
    {
        Task AddAsync(Transaction transaction, CancellationToken cancellationToken = default);
        Task<Transaction?> GetByIdAsync(TransactionId id, CancellationToken cancellationToken = default);

        /// <summary>
        /// معاملات یک کارگزار (کارتابل درخواست‌های خرید + سابقه)
        /// </summary>
        Task<List<PurchaseRequestDto>> GetByBrokerIdAsync(BrokerId brokerId, CancellationToken cancellationToken = default);

        /// <summary>
        /// معاملات یک خریدار («خریدهای من»)
        /// </summary>
        Task<List<PurchaseRequestDto>> GetByBuyerIdAsync(CustomerId buyerId, CancellationToken cancellationToken = default);
    }
}
