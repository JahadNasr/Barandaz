using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Transactions.Events
{
    public sealed record TransactionShippedEvent(
    long TransactionId,
    DateTime ShippedAt
) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
