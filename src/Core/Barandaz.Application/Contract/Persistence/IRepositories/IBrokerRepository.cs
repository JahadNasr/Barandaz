using Barandaz.Application.DTO.Broker;
using Barandaz.Domian.Broker;
using Barandaz.Domian.Framework;
using Barandaz.Domian.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Contract.Persistence.IRepositories
{
    public interface IBrokerRepository : IRepository<Domian.Broker.Broker , BrokerId>
    {
        Task<Domian.Broker.Broker> GetByUserIdAsync(UserId userId , CancellationToken ct);
        Task<List<BrokerDto>> GetBrokers(CancellationToken ct);
    }
}
