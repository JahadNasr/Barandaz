using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Domian.Broker;
using Barandaz.Domian.Transactions;
using Barandaz.Domian.Framework;
using Barandaz.Domian.User;
using MediatR;

namespace Barandaz.Application.Transactions.Purchase.GetBrokerPurchaseRequests
{
    public class GetBrokerPurchaseRequestsQueryHandler
        : IRequestHandler<GetBrokerPurchaseRequestsQuery, Result<List<Application.DTO.Transactions.PurchaseRequestDto>>>
    {
        private readonly IBrokerRepository _brokerRepository;
        private readonly ITransactionRepository _transactionRepository;

        public GetBrokerPurchaseRequestsQueryHandler(
            IBrokerRepository brokerRepository,
            ITransactionRepository transactionRepository)
        {
            _brokerRepository = brokerRepository;
            _transactionRepository = transactionRepository;
        }

        public async Task<Result<List<Application.DTO.Transactions.PurchaseRequestDto>>> Handle(
            GetBrokerPurchaseRequestsQuery request,
            CancellationToken cancellationToken)
        {
            if (!long.TryParse(request.UserId, out var userId))
                return Result.Failure<List<Application.DTO.Transactions.PurchaseRequestDto>>(TransactionErrors.InvalidIds);

            var broker = await _brokerRepository.GetByUserIdAsync(UserId.From(userId), cancellationToken);
            if (broker is null)
                return Result.Failure<List<Application.DTO.Transactions.PurchaseRequestDto>>(TransactionErrors.BrokerNotFound);

            var items = await _transactionRepository.GetByBrokerIdAsync(broker.Id, cancellationToken);

            return Result.Success(items);
        }
    }
}
