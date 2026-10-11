using Barandaz.Application.IRepositories;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Framework;
using Barandaz.Domian.User;
using Barandaz.Infrastructure.SqlServer.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.SqlServer.Customer
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly BarandazDbContext _context;
        public CustomerRepository(BarandazDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Domian.Customer.Customer entity, CancellationToken ct = default)
        {
            if (entity is null)
                throw new NullReferenceException();
            await _context.Customers.AddAsync(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<Domian.Customer.Customer?> GetByIdAsync(CustomerId id, CancellationToken ct = default)
        {
            return await _context.Customers.SingleOrDefaultAsync(x => x.Id == id , ct);
        }

        public async Task<Domian.Customer.Customer> GetByUserIdAsync(long userId, CancellationToken ct = default)
        {
            return await _context.Customers.SingleOrDefaultAsync(x => x.UserId == UserId.From(userId) , ct);
        }

        public async void Remove(Domian.Customer.Customer entity)
        {
            if (entity is null)
                throw new NullReferenceException();
            _context.Customers.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async void Update(Domian.Customer.Customer entity)
        {
            if (entity is null)
                throw new NullReferenceException();
            _context.Customers.Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}
