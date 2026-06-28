using Barandaz.Domian.Offering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Contract.Persistence.IRepositories
{
    public interface IOfferingRepository : IRepository<Offering, long>
    {
        Task<IReadOnlyList<Offering>> GetByBrokerIdAsync(long brokerId, CancellationToken ct = default);
        Task<bool> ExistsAsync(long brokerId,int productId, CancellationToken ct = default);
        Task<Offering?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

        Task UpdateAsync(Offering offering, CancellationToken cancellationToken = default);

    }
}
