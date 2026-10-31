using Barandaz.Domian.Wallet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.DTO.Customer
{
    public class WalletTransactionDto
    {
        public decimal Amout { get; set; }
        public decimal BalanceAfter { get; set; }
        public WalletTransactionType Type { get; set; }
        public string Description { get; set; }
        public DateTime TransactionDate { get; set; }
    }
}
