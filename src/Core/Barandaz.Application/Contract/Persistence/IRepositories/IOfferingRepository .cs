using Barandaz.Application.DTO.Broker;
using Barandaz.Domian.Broker;
using Barandaz.Domian.Offering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Contract.Persistence.IRepositories
{
    public interface IOfferingRepository : IRepository<Offering, OfferingId>
    {
        Task<IReadOnlyList<Offering>> GetByBrokerIdAsync(BrokerId brokerId, CancellationToken ct = default);
        Task<bool> ExistsAsync(long brokerId,int productId, CancellationToken ct = default);
        Task<Offering?> GetByIdAsync(OfferingId id, CancellationToken cancellationToken = default);

        Task UpdateAsync(Offering offering, CancellationToken cancellationToken = default);
        Task<ICollection<OfferingRequestDto>> GetBrokerOfferingRequestsAsync(BrokerId brokerId, CancellationToken ct = default);

    }
}
