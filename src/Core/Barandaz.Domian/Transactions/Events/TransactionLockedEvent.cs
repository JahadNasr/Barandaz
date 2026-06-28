using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Transactions.Events
{
    public sealed record TransactionLockedEvent(
      long TransactionId,
      long EscrowAccountId,
      decimal LockedAmount,
      DateTime LockedAt
  ) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
