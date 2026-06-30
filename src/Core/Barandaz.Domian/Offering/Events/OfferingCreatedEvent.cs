using Barandaz.Domian.Common;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Offering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Offering.Events
{
    public sealed record OfferingCreatedEvent(
   OfferingId Id,
    long SupplierId,
    Weight TotalWeight,
    Money BasePrice) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
