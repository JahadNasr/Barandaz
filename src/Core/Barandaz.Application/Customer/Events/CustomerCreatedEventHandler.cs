using Barandaz.Application.Contract;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Customer.Events;
using Barandaz.Domian.IRepositories;
using Barandaz.Domian.Wallet;
using MediatR;

namespace Barandaz.Application.Customer.EventHandlers
{
    public class CustomerCreatedEventHandler
        : INotificationHandler<CustomerCreatedEvent>
    {
        private readonly IWalletRepository _walletRepository;
        private readonly IIdGenerator<long> _idGenerator;

        public CustomerCreatedEventHandler(
            IWalletRepository walletRepository,
            IIdGenerator<long> idGenerator)
        {
            _walletRepository = walletRepository;
            _idGenerator = idGenerator;
        }

        public async Task Handle(
            CustomerCreatedEvent notification,
            CancellationToken cancellationToken)
        {
            var walletResult = Wallet.Create(
                WalletId.From(_idGenerator.GetId()),
                CustomerId.From(notification.id)
            );

            if (!walletResult.IsSuccess)
                throw new InvalidOperationException(
                    walletResult.Error.ToString()
                );

            await _walletRepository.AddAsync(
                walletResult.Value,
                cancellationToken
            );
        }
    }
}