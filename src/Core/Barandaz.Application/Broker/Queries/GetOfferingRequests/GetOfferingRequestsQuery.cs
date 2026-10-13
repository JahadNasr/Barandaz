using Barandaz.Application.DTO.Broker;
using Barandaz.Domian.Framework;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Broker.Queries.GetOfferingRequests
{
    public class GetOfferingRequestsQuery : IRequest<Result<ICollection<OfferingRequestDto>>>
    {
        public long BrokerId { get; set; }
    }
}
