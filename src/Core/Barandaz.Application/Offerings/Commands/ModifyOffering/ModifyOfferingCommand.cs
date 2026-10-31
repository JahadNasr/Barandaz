using Barandaz.Domian.Framework;
using Barandaz.Domian.Offering;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Offerings.Commands.ModifyOffering
{
    public class ModifyOfferingCommand : IRequest<Result>
    {
        public string UserId { get; set; }
        public string BrokerId { get; set; }
        public string OfferingId { get; set; }
        public decimal BasePrice { get; set; }
        public decimal TotalWigth { get; set; }
        public decimal MinOrder { get; set; }
        public int DeliveyDays { get; set; }

    }
}
