using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.IRepositories;
using Barandaz.Domian.Broker;
using Barandaz.Domian.Common;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Offering;
using Barandaz.Domian.Transactions;
using Barandaz.Domian.User;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Barandaz.Application.Transactions.PurchaseFlow
{
    /* ==================================================================
       مرحله ۱ — خریدار: ثبت درخواست خرید
       ================================================================== */
    public sealed class SubmitPurchaseRequestHandler : IRequestHandler<SubmitPurchaseRequestCommand, Result<PurchaseRequestResultDto>>
    {
        private readonly IOfferingRepository _offeringRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IBrokerRepository _brokerRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IIdGenerator<long> _idGenerator;

        public SubmitPurchaseRequestHandler(
            IOfferingRepository offeringRepository,
            ICustomerRepository customerRepository,
            IBrokerRepository brokerRepository,
            ITransactionRepository transactionRepository,
            IUnitOfWork unitOfWork,
            IIdGenerator<long> idGenerator)
        {
            _offeringRepository = offeringRepository;
            _customerRepository = customerRepository;
            _brokerRepository = brokerRepository;
            _transactionRepository = transactionRepository;
            _unitOfWork = unitOfWork;
            _idGenerator = idGenerator;
        }

        public async Task<Result<PurchaseRequestResultDto>> Handle(SubmitPurchaseRequestCommand request, CancellationToken ct)
        {
            if (!long.TryParse(request.UserId, out long userId))
                return Result<PurchaseRequestResultDto>.Failure<PurchaseRequestResultDto>(
                    Error.Create("Auth.InvalidUser", "شناسه کاربر نامعتبر است. دوباره وارد شوید."));

            var buyer = await _customerRepository.GetByUserIdAsync(UserId.From(userId), ct);
            if (buyer is null)
                return Result<PurchaseRequestResultDto>.Failure<PurchaseRequestResultDto>(
                    Error.Create("Customer.NotFound", "پروفایل مشتری شما یافت نشد؛ ثبت‌نام را کامل کنید."));

            var offering = await _offeringRepository.GetByIdAsync(OfferingId.From(request.OfferingId));
            if (offering is null)
                return Result<PurchaseRequestResultDto>.Failure<PurchaseRequestResultDto>(
                    Error.Create("Offering.NotFound", "عرضه مورد نظر یافت نشد."));

            // عرضه باید روی تابلو باشد (Available یا PartiallyReserved)
            if (offering.Status != OfferingStatus.Available && offering.Status != OfferingStatus.PartiallyReserved)
                return Result<PurchaseRequestResultDto>.Failure<PurchaseRequestResultDto>(
                    Error.Create("Offering.NotTradeable", "این عرضه در وضعیت فعلی قابل معامله نیست."));

            // فروشنده نمی‌تواند خریدار عرضه خودش باشد (قاعده طلایی)
            if (offering.SupplierId == buyer.Id)
                return Result<PurchaseRequestResultDto>.Failure<PurchaseRequestResultDto>(
                    Error.Create("Purchase.SelfPurchase", "فروشنده نمی‌تواند خریدار عرضه خودش باشد."));

            // حداقل سفارش
            if (request.Quantity < offering.MinimumOrderWeight.Value)
                return Result<PurchaseRequestResultDto>.Failure<PurchaseRequestResultDto>(
                    Error.Create("Purchase.BelowMinimumOrder",
                        $"حداقل سفارش این عرضه {offering.MinimumOrderWeight.Value} کیلوگرم است."));

            // حداکثر وزن در دسترس
            if (request.Quantity > offering.AvailableWeight.Value)
                return Result<PurchaseRequestResultDto>.Failure<PurchaseRequestResultDto>(
                    Error.Create("Purchase.AboveAvailable",
                        $"حداکثر وزن در دسترس این عرضه {offering.AvailableWeight.Value} کیلوگرم است."));

            // کارگزار انتخابی خریدار باید معتبر باشد
            var broker = await _brokerRepository.GetByIdAsync(BrokerId.From(request.BrokerId), ct);
            if (broker is null)
                return Result<PurchaseRequestResultDto>.Failure<PurchaseRequestResultDto>(
                    Error.Create("Broker.NotFound", "کارگزار انتخابی یافت نشد."));

            // کارمزد پلتفرم: ۲٪ (قابل انتقال به تنظیمات محصول در آینده)
            var unitPrice = offering.BasePrice;
            var total = unitPrice.Amount * request.Quantity;
            var fee = Money.Create(Math.Round(total * 0.02m, 2), unitPrice.Currency);

            Result<Transaction> txRes = Transaction.Create(
                TransactionId.From(_idGenerator.GetId()),
                offering.Id.Value,
                buyer.Id.Value,
                offering.SupplierId.Value,
                request.Quantity,
                unitPrice,
                fee,
                settlementWindowDays: 10,
                brokerId: broker.Id.Value);

            if (!txRes.IsSuccess)
                return Result<PurchaseRequestResultDto>.Failure<PurchaseRequestResultDto>(txRes.Error);

            await _transactionRepository.AddAsync(txRes.Value, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            // کد رهگیری فقط پس از قفل اعتبار کارگزار صادر می‌شود — الان فقط شناسه
            return Result.Success(new PurchaseRequestResultDto(txRes.Value.Id.Value, null));
        }
    }

    /* ==================================================================
       مرحله ۲ — کارگزار خرید: تایید = قفل اعتبار + رزرو وزن + کد رهگیری
       ================================================================== */
    public sealed class ApprovePurchaseRequestHandler : IRequestHandler<ApprovePurchaseRequestCommand, Result<TrackingCodeDto>>
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IOfferingRepository _offeringRepository;
        private readonly IBrokerRepository _brokerRepository;
        private readonly IBrokerCreditRepositpory _creditRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ApprovePurchaseRequestHandler(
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

        public async Task<Result<TrackingCodeDto>> Handle(ApprovePurchaseRequestCommand request, CancellationToken ct)
        {
            if (!long.TryParse(request.UserId, out long userId))
                return Result<TrackingCodeDto>.Failure<TrackingCodeDto>(
                    Error.Create("Auth.InvalidUser", "شناسه کاربر نامعتبر است."));

            var broker = await _brokerRepository.GetByUserIdAsync(UserId.From(userId), ct);
            if (broker is null)
                return Result<TrackingCodeDto>.Failure<TrackingCodeDto>(
                    Error.Create("Broker.NotFound", "پروفایل کارگزاری شما یافت نشد."));

            var tx = await _transactionRepository.GetByIdAsync(TransactionId.From(request.TransactionId), ct);
            if (tx is null)
                return Result<TrackingCodeDto>.Failure<TrackingCodeDto>(
                    Error.Create("Transaction.NotFound", "معامله یافت نشد."));

            // فقط کارگزارِ انتخابیِ این خرید می‌تواند تایید کند
            if (tx.BrokerId != broker.Id.Value)
                return Result<TrackingCodeDto>.Failure<TrackingCodeDto>(
                    Error.Create("Transaction.NotYourRequest", "این درخواست خرید برای شما ثبت نشده است."));

            if (tx.Status != TransactionStatus.PendingCreditCheck)
                return Result<TrackingCodeDto>.Failure<TrackingCodeDto>(
                    Error.Create("Transaction.AlreadyProcessed", "این درخواست قبلاً پاسخ داده شده است."));

            // قفل اعتبار کارگزار به مبلغ کل معامله (قلب سیستم)
            var credit = await _creditRepository.GetByBrokerIdAsync(broker.Id, ct);
            if (credit is null)
                return Result<TrackingCodeDto>.Failure<TrackingCodeDto>(
                    Error.Create("BrokerCredit.NotFound", "رکورد اعتبار شما یافت نشد؛ با پشتیبانی تماس بگیرید."));

            Result lockRes = credit.Lock(tx.Id.Value, tx.TotalAmount);
            if (!lockRes.IsSuccess)
                return Result<TrackingCodeDto>.Failure<TrackingCodeDto>(lockRes.Error);

            // رزرو وزن از عرضه
            var offering = await _offeringRepository.GetByIdAsync(OfferingId.From(tx.OfferingId));
            if (offering is null)
                return Result<TrackingCodeDto>.Failure<TrackingCodeDto>(
                    Error.Create("Offering.NotFound", "عرضه این معامله یافت نشد."));

            Result reserveRes = offering.Reserve(Weight.Create(tx.Quantity, "کیلوگرم"));
            if (!reserveRes.IsSuccess)
                return Result<TrackingCodeDto>.Failure<TrackingCodeDto>(reserveRes.Error);

            // قفل معامله + صدور کد رهگیری واقعی
            string trackingCode = $"TH-{tx.OfferingId}-TRK-{tx.Id.Value}";
            Result lockTx = tx.Lock(trackingCode, null);
            if (!lockTx.IsSuccess)
                return Result<TrackingCodeDto>.Failure<TrackingCodeDto>(lockTx.Error);

            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(new TrackingCodeDto(trackingCode));
        }
    }

    /* ==================================================================
       رد درخواست خرید (بدون قفل اعتبار)
       ================================================================== */
    public sealed class RejectPurchaseRequestHandler : IRequestHandler<RejectPurchaseRequestCommand, Result>
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IBrokerRepository _brokerRepository;
        private readonly IUnitOfWork _unitOfWork;

        public RejectPurchaseRequestHandler(
            ITransactionRepository transactionRepository,
            IBrokerRepository brokerRepository,
            IUnitOfWork unitOfWork)
        {
            _transactionRepository = transactionRepository;
            _brokerRepository = brokerRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(RejectPurchaseRequestCommand request, CancellationToken ct)
        {
            if (!long.TryParse(request.UserId, out long userId))
                return Result.Failure(Error.Create("Auth.InvalidUser", "شناسه کاربر نامعتبر است."));

            var broker = await _brokerRepository.GetByUserIdAsync(UserId.From(userId), ct);
            if (broker is null)
                return Result.Failure(Error.Create("Broker.NotFound", "پروفایل کارگزاری شما یافت نشد."));

            var tx = await _transactionRepository.GetByIdAsync(TransactionId.From(request.TransactionId), ct);
            if (tx is null)
                return Result.Failure(Error.Create("Transaction.NotFound", "معامله یافت نشد."));

            if (tx.BrokerId != broker.Id.Value)
                return Result.Failure(Error.Create("Transaction.NotYourRequest", "این درخواست خرید برای شما ثبت نشده است."));

            if (tx.Status != TransactionStatus.PendingCreditCheck)
                return Result.Failure(Error.Create("Transaction.AlreadyProcessed", "این درخواست قبلاً پاسخ داده شده است."));

            Result cancelRes = tx.Cancel();
            if (!cancelRes.IsSuccess)
                return cancelRes;

            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
    }
}
