using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.DTO.Broker;
using Barandaz.Domian.Broker;
using Barandaz.Domian.Framework;
using Barandaz.Domian.User;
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
        private readonly IBrokerRepository _brokerRepository;
        public GetOfferingRequestsQueryHandler(IOfferingRepository offeringRepository , IBrokerRepository brokerRepository)
        {
            _offeringRepository = offeringRepository;
            _brokerRepository = brokerRepository;
        }
        public async Task<Result<ICollection<OfferingRequestDto>>> Handle(GetOfferingRequestsQuery request, CancellationToken cancellationToken)
        {
            if (!long.TryParse(request.UserId, out long userId))
                return Result.Failure<ICollection<OfferingRequestDto>>(BrokerErrors.UserNotFoundError());
            Domian.Broker.Broker? broker = await _brokerRepository.GetByUserIdAsync(UserId.From(userId), cancellationToken);
            if (broker is null)
                return Result.Failure<ICollection<OfferingRequestDto>>(BrokerErrors.UserNotFoundError());
            ICollection<OfferingRequestDto> list = await _offeringRepository.GetBrokerOfferingRequestsAsync(broker.Id);
            return Result.Success(list);
        }
    }
}
