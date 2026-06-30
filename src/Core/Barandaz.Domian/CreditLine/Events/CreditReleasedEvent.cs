using Barandaz.Domian.Common;
using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.CreditLine.Events
{

    public sealed record CreditReleasedEvent(
      CreditLineId CreditLineId,
      string paymentReferenceId,
      Money ReleasedAmount,
      Money AvailableCredit
  ) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }

}
