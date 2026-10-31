using Barandaz.Application.DTO.Broker;
using Barandaz.Domian.Framework;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Broker.Queries.GetBrokerOfferings
{
    public class GetBrokerOfferingsQuery : IRequest<Result<List<BrokerOfferingDto>>>
    {
        public string UserId { get; set; }
    }
}
