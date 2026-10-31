using Barandaz.Domian.Common;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Wallet.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Wallet
{
    public class Wallet : AggregateRoot<WalletId>
    {
        public CustomerId CustomerId { get; private set; }
        public Money Balance { get; private set; }
        public WalletStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? ActivatedAt { get; private set; }
        public string? BankWalletId { get; private set; }  // شناسه کیف پول در بانک
        public string? ErrorMessage { get; private set; }

        private readonly List<WalletTransaction> _transactions = new(); // لیست تراکنش ها
        public IReadOnlyCollection<WalletTransaction> Transactions => _transactions.AsReadOnly();

        private Wallet() { }

        private Wallet(WalletId id , CustomerId customerId)
        {
            Id = id;
            CustomerId = customerId;
            Balance = Money.Create(0, "IRR");
            Status = WalletStatus.InProgress;
            CreatedAt = DateTime.UtcNow;
        }

        public static Result<Wallet> Create(WalletId id ,CustomerId customerId)
        {
            if (customerId.Value <= 0 || customerId is null)
                return Result.Failure<Wallet>(WalletErrors.CustomerIdInvalidError(customerId.Value));
            if(id is null)
                return Result.Failure<Wallet>(WalletErrors.WalletIdNullError(customerId.Value));

            var wallet = new Wallet(id , customerId);
            wallet.AddDomainEvent(new WalletCreationRequestedEvent(wallet.Id.Value, customerId.Value));
            return Result<Wallet>.Success(wallet);
        }
        
        public Result Activate(string bankWalletId)
        {
            if (Status is not WalletStatus.InProgress)
                return Result.Failure(WalletErrors.NotAtInProgressStateError(Id.Value , CustomerId.Value));

            if (string.IsNullOrWhiteSpace(bankWalletId))
                return Result.Failure(WalletErrors.BankWalletIdNullError(Id.Value , CustomerId.Value));

            Status = WalletStatus.Active;
            BankWalletId = bankWalletId;
            ActivatedAt = DateTime.UtcNow;
            AddDomainEvent(new WalletActivatedEvent(Id.Value, CustomerId.Value, bankWalletId));
            return Result.Success();
        }
        
        public Result Deactivate(string errorMessage)
        {
            if (Status is not WalletStatus.InProgress)
                return Result.Failure(WalletErrors.NotAtInProgressStateError(Id.Value , CustomerId.Value));

            if (string.IsNullOrWhiteSpace(errorMessage))
                return Result.Failure(WalletErrors.ErrorMessageNullError(Id.Value , CustomerId.Value));

            Status = WalletStatus.Inactive;
            ErrorMessage = errorMessage;
            AddDomainEvent(new WalletDeactivatedEvent(Id.Value, CustomerId.Value, errorMessage));
            return Result.Success();
        }

        public Result Deposit(Money amount, string description)
        {
            if (Status != WalletStatus.Active)
                return Result.Failure(WalletErrors.WalletIsInactiveError(Id.Value , CustomerId.Value));

            if (amount.Amount <= 0)
                return Result.Failure(WalletErrors.AmountIsLessThanZero(Id.Value , CustomerId.Value   ));

            Balance = Money.Create(Balance.Amount + amount.Amount, Balance.Currency);

            _transactions.Add(new WalletTransaction(
                _transactions.First().Id , 
                Id ,
                WalletTransactionType.Deposit,
                amount,
                Balance.Amount,
                description
            ));

            AddDomainEvent(new WalletDepositedEvent(Id.Value, CustomerId.Value, amount.Amount));
            return Result.Success();
        }


        public Result Withdraw(Money amount, string description)
        {
            if (Status != WalletStatus.Active)
                return Result.Failure(WalletErrors.WalletIsInactiveError(Id.Value , CustomerId.Value));

            if (amount.Amount <= 0)
                return Result.Failure(WalletErrors.AmountIsLessThanZero(Id.Value, CustomerId.Value));

            if (amount.Amount > Balance.Amount)
                return Result.Failure(WalletErrors.NegativeBalenceError(Id.Value  ,CustomerId.Value));

            Balance = Money.Create(Balance.Amount - amount.Amount, Balance.Currency);

            _transactions.Add(new WalletTransaction(
                _transactions.First().Id,
                Id,
                WalletTransactionType.Withdraw,
                amount,
                Balance.Amount,
                description
            ));

            AddDomainEvent(new WalletWithdrawnEvent(Id.Value, CustomerId.Value, amount.Amount));
            return Result.Success();
        }
    }
}
