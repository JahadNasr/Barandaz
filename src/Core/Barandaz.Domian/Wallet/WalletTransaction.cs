using Barandaz.Domian.Common;
using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Wallet
{
    public class WalletTransaction : Entity<long>
    {
        public WalletId WalletId { get; set; }
        public WalletTransactionType Type { get; private set; }
        public Money Amount { get; private set; }
        public decimal BalanceAfter { get; private set; }
        public string Description { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private WalletTransaction() { }

        public WalletTransaction(
            long id , 
            WalletId walletId ,
            WalletTransactionType type,
            Money amount,
            decimal balanceAfter,
            string description,
            long? relatedTransactionId = null)
        {
            Id = id;
            WalletId = walletId;
            Type = type;
            Amount = amount;
            BalanceAfter = balanceAfter;
            Description = description;
            CreatedAt = DateTime.UtcNow;
        }
    }
}
