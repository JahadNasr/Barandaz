using Barandaz.Domian.Broker;
using Barandaz.Domian.Validity;
using Barandaz.Domian.Validity.Barandaz.Domian.Broker_Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Contract.Persistence.IRepositories
{
    public interface IBrokerCreditRepositpory : IRepository<Broker_Credit , BrokerCreditId>
    {
        Task<Broker_Credit?> GetByBrokerIdAsync(BrokerId broker, CancellationToken ct);
    }
}
