using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Transactions;
using Barandaz.Domian.User;
using MediatR;

namespace Barandaz.Application.Transactions.Purchase.RejectPurchaseRequest
{
    public class RejectPurchaseRequestCommandHandler
        : IRequestHandler<RejectPurchaseRequestCommand, Result>
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IBrokerRepository _brokerRepository;
        private readonly IUnitOfWork _unitOfWork;

        public RejectPurchaseRequestCommandHandler(
            ITransactionRepository transactionRepository,
            IBrokerRepository brokerRepository,
            IUnitOfWork unitOfWork)
        {
            _transactionRepository = transactionRepository;
            _brokerRepository = brokerRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(
            RejectPurchaseRequestCommand request,
            CancellationToken cancellationToken)
        {
            if (!long.TryParse(request.UserId, out var userId) ||
                !long.TryParse(request.TransactionId, out var transactionId))
                return Result.Failure(TransactionErrors.InvalidIds);

            var broker = await _brokerRepository.GetByUserIdAsync(UserId.From(userId), cancellationToken);
            if (broker is null)
                return Result.Failure(TransactionErrors.BrokerNotFound);

            var transaction = await _transactionRepository.GetByIdAsync(
                TransactionId.From(transactionId), cancellationToken);

            if (transaction is null)
                return Result.Failure(TransactionErrors.TransactionNotFound);

            if (transaction.BrokerId != broker.Id.Value)
                return Result.Failure(TransactionErrors.NotAssignedBroker);

            if (transaction.Status != TransactionStatus.PendingBrokerApproval)
                return Result.Failure(TransactionErrors.NotPendingApproval);

            var rejectRes = transaction.Reject();
            if (!rejectRes.IsSuccess)
                return rejectRes;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
