using Barandaz.Domian.Framework;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Offerings.Commands.SendOfferingRequestToBroker
{
    public class SendOfferingRequestToBrokerCommand : IRequest<Result>
    {
        public string OfferingId { get; set; }
        public string BrokerId { get; set; }
    }
}
