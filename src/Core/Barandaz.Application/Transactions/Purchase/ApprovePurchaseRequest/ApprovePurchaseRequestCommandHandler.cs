using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.DTO.Transactions;
using Barandaz.Domian.Common;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Offering;
using Barandaz.Domian.Transactions;
using Barandaz.Domian.User;
using MediatR;

namespace Barandaz.Application.Transactions.Purchase.ApprovePurchaseRequest
{
    /// <summary>
    /// مرحله ۲ خرید (BPMN): کارگزار خریدار درخواست را تأیید می‌کند؛
    /// به معنای قفل اعتبار کارگزار به مبلغ معامله + رزرو وزن عرضه است.
    /// </summary>
    public class ApprovePurchaseRequestCommandHandler
        : IRequestHandler<ApprovePurchaseRequestCommand, Result<ApprovePurchaseRequestResultDto>>
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IOfferingRepository _offeringRepository;
        private readonly IBrokerRepository _brokerRepository;
        private readonly IBrokerCreditRepositpory _creditRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ApprovePurchaseRequestCommandHandler(
            ITransactionRepository transactionRepository,
            IOfferingRepository offeringRepository,
            IBrokerRepository brokerRepository,
            IBrokerCreditRepositpory creditRepository,
            IUnitOfWork unitOfWork)
        {
            _transactionRepository = transactionRepository;
            _offeringRepository = offeringRepository;
            _brokerRepository = brokerRepository;
            _creditRepository = creditRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<ApprovePurchaseRequestResultDto>> Handle(
            ApprovePurchaseRequestCommand request,
            CancellationToken cancellationToken)
        {
            if (!long.TryParse(request.UserId, out var userId) ||
                !long.TryParse(request.TransactionId, out var transactionId))
                return Result.Failure<ApprovePurchaseRequestResultDto>(TransactionErrors.InvalidIds);

            var broker = await _brokerRepository.GetByUserIdAsync(UserId.From(userId), cancellationToken);
            if (broker is null)
                return Result.Failure<ApprovePurchaseRequestResultDto>(TransactionErrors.BrokerNotFound);

            var transaction = await _transactionRepository.GetByIdAsync(
                TransactionId.From(transactionId), cancellationToken);

            if (transaction is null)
                return Result.Failure<ApprovePurchaseRequestResultDto>(TransactionErrors.TransactionNotFound);

            if (transaction.BrokerId != broker.Id.Value)
                return Result.Failure<ApprovePurchaseRequestResultDto>(TransactionErrors.NotAssignedBroker);

            if (transaction.Status != TransactionStatus.PendingBrokerApproval)
                return Result.Failure<ApprovePurchaseRequestResultDto>(TransactionErrors.NotPendingApproval);

            /* قفل اعتبار کارگزار به مبلغ کل معامله */
            var credit = await _creditRepository.GetByBrokerIdAsync(broker.Id, cancellationToken);
            if (credit is null)
                return Result.Failure<ApprovePurchaseRequestResultDto>(TransactionErrors.BrokerCreditNotFound);

            var lockRes = credit.Lock(transactionId, transaction.TotalAmount);
            if (!lockRes.IsSuccess)
                return Result.Failure<ApprovePurchaseRequestResultDto>(lockRes.Error);

            /* تغییر وضعیت معامله به قفل‌شده */
            var transactionLockRes = transaction.Lock($"ESCROW-{transactionId}", null);
            if (!transactionLockRes.IsSuccess)
                return Result.Failure<ApprovePurchaseRequestResultDto>(transactionLockRes.Error);

            /* رزرو وزن در عرضه */
            var offering = await _offeringRepository.GetByIdAsync(
                OfferingId.From(transaction.OfferingId), cancellationToken);

            if (offering is null)
                return Result.Failure<ApprovePurchaseRequestResultDto>(TransactionErrors.InvalidIds);

            var reserveRes = offering.Reserve(
                Weight.Create(transaction.Quantity, offering.TotalWeight.Unit));

            if (!reserveRes.IsSuccess)
                return Result.Failure<ApprovePurchaseRequestResultDto>(reserveRes.Error);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(new ApprovePurchaseRequestResultDto
            {
                TransactionId = transactionId.ToString(),
                TrackingCode = transaction.TrackingCode,
                LockedAmount = transaction.TotalAmount.Amount,
            });
        }
    }
}
