using Barandaz.Domian.Customer;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Wallet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.IRepositories
{
    public interface IWalletRepository
    {
        Task<Result<Wallet.Wallet?>> GetByIdAsync(WalletId id, CancellationToken ct = default);
        Task<Result<Wallet.Wallet?>> GetByCustomerIdAsync(CustomerId customerId, CancellationToken ct = default);
        Task<Result> AddAsync(Wallet.Wallet wallet, CancellationToken ct = default);
    }
}