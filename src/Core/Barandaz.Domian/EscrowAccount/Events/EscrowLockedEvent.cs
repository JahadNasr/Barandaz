using Barandaz.Domian.Common;
using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.EscrowAccount.Events
{
    public sealed record EscrowLockedEvent(
       EscrowAccountId EscrowAccountId,
       Money LockedAmount,
       DateTime LockedAt
   ) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
