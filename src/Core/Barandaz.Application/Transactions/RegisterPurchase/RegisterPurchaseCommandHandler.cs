using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.Framework.Commands;
using Barandaz.Domian.Common;
using Barandaz.Domian.CreditLine;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Offering;
using Barandaz.Domian.Transactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Transactions.RegisterPurchase
{
    internal sealed class RegisterPurchaseCommandHandler(
     IOfferingRepository offeringRepository,
     ITransactionRepository transactionRepository ,
     IIdGenerator<long> _idGenerator
     ) : ICommandHandler<RegisterPurchaseCommand, RegisterPurchaseResult>
    {
        public async Task<Result<RegisterPurchaseResult>> Handle(RegisterPurchaseCommand cmd, CancellationToken ct)
        {
            var offering = await offeringRepository.GetByIdAsync(OfferingId.From(cmd.OfferingId), ct)
                ?? throw new NotFoundException(nameof(Offering), cmd.OfferingId);

            var weight = Weight.Create(cmd.Quantity, offering.TotalWeight.Unit);  

            offering.Reserve(weight);

            var transaction = Transaction.Create(
                id: TransactionId.From(_idGenerator.GetId()) , 
                offeringId: cmd.OfferingId,
                buyerId: cmd.BuyerId,
                quantity: weight.Value,
                unitPrice: offering.BasePrice,
                settlementWindowDays: cmd.SettlementWindowDays,
                brokerId: cmd.BrokerId ,
                sellerId : cmd.SellerId , 
                platformFee : cmd.PlatformFee
                );

            await transactionRepository.AddAsync(transaction.Value, ct);

            await offeringRepository.UpdateAsync(offering,ct);

            return new RegisterPurchaseResult(transaction.Value.Id.Value);
        }
    }
}
