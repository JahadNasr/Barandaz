using Barandaz.Domian.Common;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Supply;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Customer.Commands.SupplyRequest
{
    public class SupplyRequestCommand : IRequest<Result>
    {
        public long CustomerId { get; set; }
        public decimal MinOrder { get; set; }
        public string Description { get; set; }
        public int ExpireMonthCount { get; set; }
        public int DeliveryMonthCount { get; set; }
        public Address Address { get; set; }
        public List<SupplyItem> Items { get; set; }
    }
}
