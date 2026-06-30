using Barandaz.Domian.Common;
using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.CreditLine.Events
{
    public class CreditReservationCancelledEvent(
        CreditLineId CreditLineId,
        long OrderId,
      Money ReservedAmount,
      Money AvailableCredit
  ) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
