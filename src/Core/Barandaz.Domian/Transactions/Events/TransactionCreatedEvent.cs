using Barandaz.Domian.Common;
using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Transactions.Events
{
    public sealed record TransactionCreatedEvent(
      TransactionId TransactionId,
      long BuyerId,
      long SellerId,
      Money TotalAmount) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }

    public sealed record FundsLockedEvent(
        TransactionId TransactionId,
        string EscrowReference) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
