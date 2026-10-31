using Barandaz.Application.DTO.Customer;
using Barandaz.Domian.Framework;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Broker.Commands.SendRequestToModification
{
    public class SendRequestToModificationCommand : IRequest<Result>
    {
        public string SupplierId { get; set; }
        public string Broker_UserId { get; set; }
        public string OfferingId { get; set; }
        public string Message { get; set; }
    }
}
