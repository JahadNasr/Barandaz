using Barandaz.Application.DTO.Board;
using Barandaz.Application.DTO.Broker;
using Barandaz.Application.DTO.Customer;
using Barandaz.Domian.Broker;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Offering;
using Barandaz.Domian.User;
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
        Task<List<CustomerOfferingDto>> GetOfferingsByIdAsync(CustomerId userId , CancellationToken ct);
        Task<List<CustomerOfferingDto>> GetActiveOfferingsByIdAsync(CustomerId userId , CancellationToken ct);
        Task<List<CustomerModificationRequirementOfferingsDto>> GetModificationRequirementOfferingsByIdAsync(CustomerId userId , CancellationToken ct);
        Task<List<BrokerOfferingDto>> GetBrokerOfferings(BrokerId brokerId , CancellationToken ct);
        Task<List<BoardOfferingDto>> GetBoardOfferings(CancellationToken ct);
        Task<bool> ExistsAsync(long brokerId,int productId, CancellationToken ct = default);
        Task<Offering?> GetByIdAsync(OfferingId id, CancellationToken cancellationToken = default);

        Task UpdateAsync(Offering offering, CancellationToken cancellationToken = default);
        Task<int> CountOfBrokersActiveOfferings(BrokerId brokerId, CancellationToken cancellationToken = default);
        Task<ICollection<OfferingRequestDto>> GetBrokerOfferingRequestsAsync(BrokerId brokerId, CancellationToken ct = default);

    }
}
