using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Domian.Transactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.SqlServer.Transactions
{
    public sealed class TransactionRepository : ITransactionRepository
    {
        public Task AddAsync(Domian.Transactions.Transaction transaction, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<Domian.Transactions.Transaction?> GetByIdAsync(TransactionId id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
