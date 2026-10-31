using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Domian.Broker;
using Barandaz.Domian.Validity;
using Barandaz.Domian.Validity.Barandaz.Domian.Broker_Credit;
using Barandaz.Infrastructure.SqlServer.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.SqlServer.BrokerCredit
{
    public class BrokerCreditRepository : IBrokerCreditRepositpory
    {
        private readonly BarandazDbContext _context;
        public BrokerCreditRepository(BarandazDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Broker_Credit entity, CancellationToken ct = default) =>
            await _context.BrokerCredits.AddAsync(entity);

        public async Task<Broker_Credit?> GetByBrokerIdAsync(BrokerId broker, CancellationToken ct) =>

            await _context.BrokerCredits.SingleOrDefaultAsync(x => x.BrokerId == broker);
        public async Task<Broker_Credit?> GetByIdAsync(BrokerCreditId id, CancellationToken ct = default) =>
            await _context.BrokerCredits.SingleOrDefaultAsync(x => x.Id == id);


        public void Update(Broker_Credit entity) =>
            _context.BrokerCredits.Update(entity);

        void IRepository<Broker_Credit, BrokerCreditId>.Remove(Broker_Credit entity) =>
            _context.BrokerCredits.Remove(entity);

    }
}
