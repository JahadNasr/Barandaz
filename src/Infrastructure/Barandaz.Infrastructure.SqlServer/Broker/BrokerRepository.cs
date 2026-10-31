using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.DTO.Broker;
using Barandaz.Domian.Broker;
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

namespace Barandaz.Infrastructure.SqlServer.Broker
{
    public class BrokerRepository : IBrokerRepository
    {
        private readonly BarandazDbContext _context;
        public BrokerRepository(BarandazDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Domian.Broker.Broker entity, CancellationToken ct = default)
        {
            if (entity is null)
                throw new NullReferenceException();
            await _context.Brokers.AddAsync(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<List<BrokerDto>> GetBrokers(CancellationToken ct)
        {
            return await _context.Brokers
                .AsNoTracking()
                .Select(x => new BrokerDto
                {
                    Id= x.Id.ToString() ,
                    Name= x.Name,
                    LastName= x.LastName,
                    CountOfAllBrokerage= _context.Offerings.Count(y => y.SupplierBrokerId == x.Id),
                    CountOfSuccessBrokerage= _context.Offerings.Count(y => y.SupplierBrokerId == x.Id && y.Status == Domian.Offering.OfferingStatus.Sold)

                }).ToListAsync(ct);
        }


        public async Task<Domian.Broker.Broker?> GetByIdAsync(BrokerId id, CancellationToken ct = default)
        {
            return await _context.Brokers.SingleOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task<Domian.Broker.Broker> GetByUserIdAsync(UserId userId, CancellationToken ct = default)
        {
            return await _context.Brokers.SingleOrDefaultAsync(x => x.UserId == userId, ct);
        }

        public async void Remove(Domian.Broker.Broker entity)
        {
            if (entity is null)
                throw new NullReferenceException();
            _context.Brokers.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async void Update(Domian.Broker.Broker entity)
        {
            if (entity is null)
                throw new NullReferenceException();
            _context.Brokers.Update(entity);
            await _context.SaveChangesAsync();
        }
    }
    
}
