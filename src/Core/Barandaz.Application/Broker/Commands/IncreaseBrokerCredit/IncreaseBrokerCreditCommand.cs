using Barandaz.Domian.Framework;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Broker.Commands.IncreaseBrokerCredit
{
    public class IncreaseBrokerCreditCommand : IRequest<Result>
    {
        public string UserId { get; set; }
        public decimal amount { get; set; }
    }
}
