using Barandaz.Application.IRepositories;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Transactions;
using Barandaz.Domian.User;
using MediatR;

namespace Barandaz.Application.Transactions.Purchase.GetCustomerPurchases
{
    public class GetCustomerPurchasesQueryHandler
        : IRequestHandler<GetCustomerPurchasesQuery, Result<List<Application.DTO.Transactions.PurchaseRequestDto>>>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly ITransactionRepository _transactionRepository;

        public GetCustomerPurchasesQueryHandler(
            ICustomerRepository customerRepository,
            ITransactionRepository transactionRepository)
        {
            _customerRepository = customerRepository;
            _transactionRepository = transactionRepository;
        }

        public async Task<Result<List<Application.DTO.Transactions.PurchaseRequestDto>>> Handle(
            GetCustomerPurchasesQuery request,
            CancellationToken cancellationToken)
        {
            if (!long.TryParse(request.UserId, out var userId))
                return Result.Failure<List<Application.DTO.Transactions.PurchaseRequestDto>>(TransactionErrors.InvalidIds);

            var customer = await _customerRepository.GetByUserIdAsync(UserId.From(userId), cancellationToken);
            if (customer is null)
                return Result.Failure<List<Application.DTO.Transactions.PurchaseRequestDto>>(TransactionErrors.CustomerNotRegistered);

            var items = await _transactionRepository.GetByBuyerIdAsync(customer.Id, cancellationToken);

            return Result.Success(items);
        }
    }
}
