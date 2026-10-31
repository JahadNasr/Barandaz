using Barandaz.Domian.Common;
using Barandaz.Domian.Wallet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.DTO.Customer
{
    public class CustomerWalletDto
    {
        public decimal Balance { get; set; }
        public WalletStatus Status { get; set; }
        public List<WalletTransactionDto> Transaction { get; set; }
    }
}
