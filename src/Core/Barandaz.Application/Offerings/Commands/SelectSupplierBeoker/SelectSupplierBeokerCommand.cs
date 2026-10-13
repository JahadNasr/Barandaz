using Barandaz.Domian.Framework;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Offerings.Commands.SelectSupplierBeoker
{
    public class SelectSupplierBeokerCommand : IRequest<Result>
    {
        public long BrokerId { get; set; }
        public long OfferingId { get; set; }
    }
}
