using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.DTO.Broker;
using Barandaz.Domian.Framework;
using Barandaz.Domian.User;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Broker.Queries.GetBrokerOfferings
{
    public class GetBrokerOfferingsQueryHandler : IRequestHandler<GetBrokerOfferingsQuery, Result<List<BrokerOfferingDto>>>
    {
        private readonly IOfferingRepository _offeringRepository;
        private readonly IBrokerRepository _brokerRepository;
        public GetBrokerOfferingsQueryHandler(IOfferingRepository offeringRepository , IBrokerRepository brokerRepository)
        {
            _offeringRepository = offeringRepository;
            _brokerRepository = brokerRepository;
        }
        public async Task<Result<List<BrokerOfferingDto>>> Handle(GetBrokerOfferingsQuery request, CancellationToken cancellationToken)
        {
            if (!long.TryParse(request.UserId, out long userId))
                return Result.Failure<List<BrokerOfferingDto>>(BrokerErrors.UserNotFoundError());
            Domian.Broker.Broker? broker = await _brokerRepository.GetByUserIdAsync(UserId.From(userId), cancellationToken);
            if(broker is null)
                return Result.Failure<List<BrokerOfferingDto>>(BrokerErrors.UserNotFoundError());
                
            return Result.Success(await _offeringRepository.GetBrokerOfferings(broker.Id , cancellationToken));
        }
    }
}
