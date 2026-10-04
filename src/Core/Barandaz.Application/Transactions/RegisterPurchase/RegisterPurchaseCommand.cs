using Barandaz.Application.Framework.Commands;
using Barandaz.Domian.Common;
using Barandaz.Domian.Transactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Transactions.RegisterPurchase
{
    public sealed record RegisterPurchaseCommand(
        long OfferingId,
        long BuyerId,
        decimal Quantity,
        string Currency,
        SettlementMethod SettlementMethod,
        int SettlementWindowDays,
        long SellerId ,
        Money PlatformFee ,
        long? BrokerId = null 
    ) : ICommand<RegisterPurchaseResult>;

    public sealed record RegisterPurchaseResult(long TransactionId);
}
