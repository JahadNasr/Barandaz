using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.DTO.Broker;
using Barandaz.Domian.Broker;
using Barandaz.Domian.Framework;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Broker.Queries.GetOfferingRequests
{
    public class GetOfferingRequestsQueryHandler : IRequestHandler<GetOfferingRequestsQuery, Result<ICollection<OfferingRequestDto>>>
    {
        private readonly IOfferingRepository _offeringRepository;
        public GetOfferingRequestsQueryHandler(IOfferingRepository offeringRepository)
        {
            _offeringRepository = offeringRepository;
        }
        public async Task<Result<ICollection<OfferingRequestDto>>> Handle(GetOfferingRequestsQuery request, CancellationToken cancellationToken)
        {
            ICollection<OfferingRequestDto> list = await _offeringRepository.GetBrokerOfferingRequestsAsync(BrokerId.From(request.BrokerId));
            return Result.Success(list);
        }
    }
}
