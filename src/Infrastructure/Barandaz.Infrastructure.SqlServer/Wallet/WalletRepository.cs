using Barandaz.Application.DTO.Customer;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Framework;
using Barandaz.Domian.IRepositories;
using Barandaz.Domian.Wallet;
using Barandaz.Infrastructure.SqlServer.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.SqlServer.Wallet
{
    public class WalletRepository : IWalletRepository
    {
        private readonly BarandazDbContext _context;
        public WalletRepository(BarandazDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Domian.Wallet.Wallet wallet, CancellationToken ct = default)
            => await _context.Wallets.AddAsync(wallet);

        public async Task<CustomerWalletDto?> GetByCustomerIdAsync(CustomerId customerId, CancellationToken ct = default) =>
            await _context.Wallets
                .Where(x => x.CustomerId == customerId)
                .Include(x => x.Transactions)
                .Select(x => new CustomerWalletDto
                {
                    Balance = x.Balance.Amount , 
                    Status = x.Status , 
                    Transaction = x.Transactions.Select(y => new WalletTransactionDto
                    {
                        Amout = y.Amount.Amount , 
                        BalanceAfter = y.BalanceAfter , 
                        Type = y.Type , 
                        Description = y.Description , 
                        TransactionDate = y.CreatedAt
                    }).ToList()
                }).FirstOrDefaultAsync();

        public async Task<Domian.Wallet.Wallet?> GetByIdAsync(WalletId id, CancellationToken ct = default) =>
            await _context.Wallets.SingleOrDefaultAsync(x => x.Id == id);

       
        public async Task<CustomerBalanceDto?> GetCustomerBalenceAsync(CustomerId customerId, CancellationToken ct = default)
        {
            return await _context.Wallets
                .AsNoTracking()
                .Where(x => x.CustomerId == customerId)
                .Select(x => new CustomerBalanceDto
                {
                    Balance = x.Balance.Amount,
                    Currency = x.Balance.Currency
                })
                .FirstOrDefaultAsync(ct);
        }
    }
}