using Barandaz.Domian.Framework;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Broker.Commands.ApproveOfferingResquest
{
    public class ApproveOfferingRequestCommand : IRequest<Result>
    {
        public string UserId { get; set; }
        public string OfferingId { get; set; }
    }
}
