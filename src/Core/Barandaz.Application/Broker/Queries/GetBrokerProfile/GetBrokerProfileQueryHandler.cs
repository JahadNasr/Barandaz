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

namespace Barandaz.Application.Broker.Queries.GetBrokerProfile
{
    public class GetBrokerProfileQueryHandler : IRequestHandler<GetBrokerProfileQuery , Result<BrokerProfileDto>>
    {
        private readonly IBrokerRepository _brokerRepository;
        private readonly IOfferingRepository _offeringRepository;
        private readonly IBrokerCreditRepositpory _creditRepository;
        public GetBrokerProfileQueryHandler(IBrokerRepository brokerRepository , IOfferingRepository offeringRepository , IBrokerCreditRepositpory brokerCreditRepositpory)
        {
            _brokerRepository = brokerRepository;
            _offeringRepository = offeringRepository;
            _creditRepository = brokerCreditRepositpory;
        }

        public async Task<Result<BrokerProfileDto>> Handle(GetBrokerProfileQuery request, CancellationToken cancellationToken)
        {
            if (!long.TryParse(request.UserId, out var userId))
                return Result.Failure<BrokerProfileDto>(BrokerErrors.UserNotFoundError());
            Domian.Broker.Broker? broker = await _brokerRepository.GetByUserIdAsync(UserId.From(userId) , cancellationToken);
            if(broker is null)
                return Result.Failure<BrokerProfileDto>(BrokerErrors.UserNotFoundError());
            var credit = await _creditRepository.GetByBrokerIdAsync(broker.Id , cancellationToken);
            if(credit is null)
                return Result.Failure<BrokerProfileDto>(BrokerErrors.CreditNotFoundError());
            var profile = new BrokerProfileDto
            {
                Name = broker.Name , 
                LastName = broker.LastName , 
                CountOfActiveOfferings = await _offeringRepository.CountOfBrokersActiveOfferings(broker.Id),
                TotalCredit = credit.TotalCredit.Amount , 
                LockedCredit = credit.LockedCredit.Amount
            };
            return Result.Success(profile);
        }
    }
}
