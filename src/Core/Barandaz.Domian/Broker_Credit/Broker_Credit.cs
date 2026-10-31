using Barandaz.Domian.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Validity
{
    using global::Barandaz.Domian.Broker;
    using global::Barandaz.Domian.BrokerCredit;
    using global::Barandaz.Domian.BrokerCredit.Events;
    using global::Barandaz.Domian.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    namespace Barandaz.Domian.Broker_Credit
    {
        public class Broker_Credit : Entity<BrokerCreditId>
        {
            public BrokerId BrokerId { get; private set; }
            public Money TotalCredit { get; private set; } = default!;
            public Money LockedCredit { get; private set; } = default!;
            public BrokerCreditStatus CreditStatus { get; private set; }

            private readonly List<ActiveLock> _activeLocks = new();
            public IReadOnlyCollection<ActiveLock> ActiveLocks => _activeLocks.AsReadOnly();

            public DateTime CreatedAt { get; private set; }
            public DateTime UpdatedAt { get; private set; }

            
            public Money AvailableCredit =>
                Money.Create(TotalCredit.Amount - LockedCredit.Amount , TotalCredit.Currency);

            private Broker_Credit() { }

            private Broker_Credit(BrokerCreditId id, BrokerId brokerId, Money totalCredit)
            {
                Id = id;
                BrokerId = brokerId;
                TotalCredit = totalCredit;
                LockedCredit = Money.Create(0, totalCredit.Currency);
                CreatedAt = DateTime.UtcNow;
                UpdatedAt = DateTime.UtcNow;
                CreditStatus = BrokerCreditStatus.Active;
            }

            public static Result<Broker_Credit> Create(BrokerCreditId id, BrokerId brokerId)
            {
                if (id is null)
                    return Result.Failure<Broker_Credit>(BrokerCreditErrors.InvalidIdError());

                if (brokerId.Value <= 0)
                    return Result.Failure<Broker_Credit>(BrokerCreditErrors.InvalidBrokerIdError());


                var brokerCredit = new Broker_Credit(id, brokerId, Money.Create(0));
                return brokerCredit;
            }

            public Result Lock(long supplyId, Money amount)
            {
                var activeCheck = EnsureActive();
                if (activeCheck.IsFailure)
                    return activeCheck;

                if (amount.Amount <= 0)
                    return Result.Failure(BrokerCreditErrors.InvalidAmonutError(Id.Value , BrokerId.Value));

                if (_activeLocks.Any(l => l.SupplyId == supplyId))
                    return Result.Failure(BrokerCreditErrors.DuplicateLockError(Id.Value , BrokerId.Value , supplyId));

                if (amount.Amount > AvailableCredit.Amount)
                    return Result.Failure(BrokerCreditErrors.InsufficientCreditError(Id.Value , BrokerId.Value));

                _activeLocks.Add(new ActiveLock(supplyId, amount));
                LockedCredit = Money.Create(LockedCredit.Amount + amount.Amount, TotalCredit.Currency);
                UpdatedAt = DateTime.UtcNow;

                return Result.Success();
            }

            public Result Unlock(long supplyId)
            {
                var activeCheck = EnsureActive();
                if (activeCheck.IsFailure)
                    return activeCheck;

                var lockItem = _activeLocks.FirstOrDefault(l => l.SupplyId == supplyId);
                if (lockItem is null)
                    return Result.Failure(BrokerCreditErrors.LockNotFoundError(Id.Value , BrokerId.Value));

                _activeLocks.Remove(lockItem);

                LockedCredit = Money.Create(LockedCredit.Amount - lockItem.Amount.Amount, TotalCredit.Currency);
                UpdatedAt = DateTime.UtcNow;

                return Result.Success();
            }

            public Result DecreaseTotalCredit(Money amount)
            {
                var activeCheck = EnsureActive();
                if (activeCheck.IsFailure)
                    return activeCheck;

                if (amount.Amount <= 0 || amount.Amount > TotalCredit.Amount)
                    return Result.Failure(BrokerCreditErrors.InvalidAmonutError(Id.Value , BrokerId.Value));

                TotalCredit = Money.Create(TotalCredit.Amount - amount.Amount, TotalCredit.Currency);
                UpdatedAt = DateTime.UtcNow;

                return Result.Success();
            }

            public Result IncreaseTotalCredit(Money amount)
            {
                var activeCheck = EnsureActive();
                if (activeCheck.IsFailure)
                    return activeCheck;

                if (amount.Amount <= 0)
                    return Result.Failure(BrokerCreditErrors.InvalidAmonutError(Id.Value, BrokerId.Value));

                TotalCredit = Money.Create(TotalCredit.Amount + amount.Amount, TotalCredit.Currency);
                UpdatedAt = DateTime.UtcNow;

                return Result.Success();
            }

            public Result Deactivate()
            {
                if (CreditStatus is not BrokerCreditStatus.Active)
                    return Result.Failure(BrokerCreditErrors.InvalidStatusTransitionError(Id.Value , BrokerId.Value));

                CreditStatus = BrokerCreditStatus.Inactive;
                UpdatedAt = DateTime.UtcNow;
                return Result.Success();
            }

            public Result Reactivate()
            {
                if (CreditStatus != BrokerCreditStatus.Inactive)
                    return Result.Failure(BrokerCreditErrors.InvalidStatusTransitionError(Id.Value , BrokerId.Value));

                CreditStatus = BrokerCreditStatus.Active;
                UpdatedAt = DateTime.UtcNow;
                return Result.Success();
            }

            private Result EnsureActive()
            {
                if (CreditStatus is BrokerCreditStatus.Active)
                    return Result.Success();
                return Result.Failure(BrokerCreditErrors.BrokerCreditInactiveError(Id.Value , BrokerId.Value));
            }
        }


        public class ActiveLock
        {
            public long SupplyId { get; private set; }
            public Money Amount { get; private set; }
            public DateTime LockedAt { get; private set; }

            private ActiveLock()
            {
                
            }

            public ActiveLock(long supplyId, Money amount)
            {
                SupplyId = supplyId;
                Amount = amount;
                LockedAt = DateTime.UtcNow;
            }
        }
    }
}
