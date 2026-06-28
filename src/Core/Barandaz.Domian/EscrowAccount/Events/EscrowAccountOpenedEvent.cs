using Barandaz.Domian.Common;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Transactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.EscrowAccount.Events
{
    public sealed record EscrowAccountOpenedEvent(
   EscrowAccountId EscrowAccountId,
   TransactionId TransactionId,
   long BuyerId,
   long SellerId,
   Money LockedAmount,
   DateTime OpenedAt
) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
