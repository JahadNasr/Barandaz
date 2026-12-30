using Barandaz.Application.IRepositories;
using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.DTO.Transactions;
using Barandaz.Domian.Broker;
using Barandaz.Domian.Common;
using Barandaz.Domian.Customer.Events;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Offering;
using Barandaz.Domian.Transactions;
using Barandaz.Domian.User;
using MediatR;

namespace Barandaz.Application.Transactions.Purchase.CreatePurchaseRequest
{
    /// <summary>
    /// مرحله ۱ خرید: ثبت درخواست خرید توسط خریدار (با انتخاب کارگزار خود).
    /// رزرو وزن و قفل اعتبار در مرحله ۲ (تأیید کارگزار) انجام می‌شود.
    /// </summary>
    public class CreatePurchaseRequestCommandHandler
        : IRequestHandler<CreatePurchaseRequestCommand, Result<CreatePurchaseRequestResultDto>>
    {
        private readonly IOfferingRepository _offeringRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly IBrokerRepository _brokerRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IIdGenerator<long> _idGenerator;

        public CreatePurchaseRequestCommandHandler(
            IOfferingRepository offeringRepository,
            ITransactionRepository transactionRepository,
            IBrokerRepository brokerRepository,
            ICustomerRepository customerRepository,
            IUnitOfWork unitOfWork,
            IIdGenerator<long> idGenerator)
        {
            _offeringRepository = offeringRepository;
            _transactionRepository = transactionRepository;
            _brokerRepository = brokerRepository;
            _customerRepository = customerRepository;
            _unitOfWork = unitOfWork;
            _idGenerator = idGenerator;
        }

        public async Task<Result<CreatePurchaseRequestResultDto>> Handle(
            CreatePurchaseRequestCommand request,
            CancellationToken cancellationToken)
        {
            if (!long.TryParse(request.UserId, out var userId) ||
                !long.TryParse(request.BrokerId, out var brokerId) ||
                !long.TryParse(request.OfferingId, out var offeringId))
            {
                return Result.Failure<CreatePurchaseRequestResultDto>(TransactionErrors.InvalidIds);
            }

            /* خریدار باید مشتری ثبت‌شده با نقش خرید باشد */
            var customer = await _customerRepository.GetByUserIdAsync(
                UserId.From(userId), cancellationToken);

            if (customer is null)
                return Result.Failure<CreatePurchaseRequestResultDto>(TransactionErrors.CustomerNotRegistered);

            if (customer.Role == CustomerRole.Seller)
                return Result.Failure<CreatePurchaseRequestResultDto>(TransactionErrors.CustomerNotBuyer);

            /* کارگزار انتخابی باید وجود داشته باشد */
            var broker = await _brokerRepository.GetByIdAsync(
                BrokerId.From(brokerId), cancellationToken);

            if (broker is null)
                return Result.Failure<CreatePurchaseRequestResultDto>(TransactionErrors.BrokerNotFound);

            /* عرضه باید روی تابلو باشد */
            var offering = await _offeringRepository.GetByIdAsync(
                OfferingId.From(offeringId), cancellationToken);

            if (offering is null)
                return Result.Failure<CreatePurchaseRequestResultDto>(TransactionErrors.InvalidIds);

            if (offering.Status != OfferingStatus.Available &&
                offering.Status != OfferingStatus.PartiallyReserved)
                return Result.Failure<CreatePurchaseRequestResultDto>(TransactionErrors.OfferingNotTradable);

            /* عرضه‌کننده نمی‌تواند خودش خریدار باشد */
            if (offering.SupplierId.Value == customer.Id.Value)
                return Result.Failure<CreatePurchaseRequestResultDto>(TransactionErrors.BuyerIsSupplier);

            /* اعتبارسنجی اولیه مقدار (رزرو قطعی در تأیید کارگزار) */
            var weight = Weight.Create(request.Quantity, offering.TotalWeight.Unit);

            if (weight.Value < offering.MinimumOrderWeight.Value)
                return Result.Failure<CreatePurchaseRequestResultDto>(TransactionErrors.BelowMinimumOrder);

            if (weight.Value > offering.AvailableWeight.Value)
                return Result.Failure<CreatePurchaseRequestResultDto>(TransactionErrors.InsufficientAvailableWeight);

            var unitPrice = offering.BasePrice;
            var platformFee = Money.Create(0, unitPrice.Currency);
            var sellerId = offering.SupplierId.Value;

            var created = Transaction.CreatePurchaseRequest(
                id: TransactionId.From(_idGenerator.GetId()),
                offeringId: offeringId,
                buyerId: customer.Id.Value,
                sellerId: sellerId,
                quantity: weight.Value,
                unitPrice: unitPrice,
                platformFee: platformFee,
                settlementWindowDays: 10,
                brokerId: brokerId);

            if (!created.IsSuccess)
                return Result.Failure<CreatePurchaseRequestResultDto>(created.Error);

            var transaction = created.Value;

            await _transactionRepository.AddAsync(transaction, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(new CreatePurchaseRequestResultDto
            {
                TransactionId = transaction.Id.Value.ToString(),
                TrackingCode = transaction.TrackingCode,
                OfferingId = offeringId.ToString(),
                Quantity = transaction.Quantity,
                Status = transaction.Status.ToString(),
            });
        }
    }
}
