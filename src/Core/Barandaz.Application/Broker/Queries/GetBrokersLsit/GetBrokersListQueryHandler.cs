using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.DTO.Broker;
using Barandaz.Domian.Framework;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Broker.Queries.GetBrokersLsit
{
    public class GetBrokersListQueryHandler : IRequestHandler<GetBrokersListQuery, Result<List<BrokerDto>>>
    {
        private readonly IBrokerRepository _brokerRepository;
        public GetBrokersListQueryHandler(IBrokerRepository brokerRepository)
        {
            _brokerRepository = brokerRepository;
        }
        public async Task<Result<List<BrokerDto>>> Handle(GetBrokersListQuery request, CancellationToken cancellationToken)
        {
            List<BrokerDto> list = await _brokerRepository.GetBrokers(cancellationToken);
            if (list is null)
                return Result.Failure<List<BrokerDto>>(BrokerErrors.ErrorInGetBrokers());
            return Result.Success(list);
        }
    }
}
