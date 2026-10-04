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
    public interface IBrokerRepository : IRepository<Broker , BrokerId>
    {
        Task<Result<Domian.Broker.Broker>> GetByUserIdAsync(long userId , CancellationToken ct);
    }
}
