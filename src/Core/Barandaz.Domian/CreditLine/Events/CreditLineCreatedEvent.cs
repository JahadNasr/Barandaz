using Barandaz.Domian.Common;
using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.CreditLine.Events
{
    public sealed record CreditLineCreatedEvent(
        long CreditLineId,
        long BuyerId,
        Money CreditLimit,
        DateTime CreatedAt
    ) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
