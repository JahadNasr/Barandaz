using Barandaz.Application.Contract;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.SqlServer.Shared
{

    public sealed class UnitOfWork : IUnitOfWork
    {
        private readonly BarandazDbContext _dbContext;
        private IDbContextTransaction _transaction;

        public UnitOfWork(BarandazDbContext dbContext , IDbContextTransaction transaction)
        {
            _dbContext = dbContext;
            _transaction = transaction;
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return _dbContext.SaveChangesAsync(cancellationToken);
        }

       
        public async Task BeginTransactionAsync(CancellationToken ct)
        {
            _transaction = await _dbContext.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync(CancellationToken ct)
        {
            await _transaction.CommitAsync();
        }
    }
}
