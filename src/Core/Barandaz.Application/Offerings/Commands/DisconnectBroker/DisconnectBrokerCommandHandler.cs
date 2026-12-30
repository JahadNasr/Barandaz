using Barandaz.Application.IRepositories;
using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Domian.Broker;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Offering;
using Barandaz.Domian.User;
using MediatR;

namespace Barandaz.Application.Offerings.Commands.DisconnectBroker
{
    public class DisconnectBrokerCommandHandler
        : IRequestHandler<DisconnectBrokerCommand, Result>
    {
        private readonly IOfferingRepository _offeringRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IBrokerCreditRepositpory _creditRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DisconnectBrokerCommandHandler(
            IOfferingRepository offeringRepository,
            ICustomerRepository customerRepository,
            IBrokerCreditRepositpory creditRepository,
            IUnitOfWork unitOfWork)
        {
            _offeringRepository = offeringRepository;
            _customerRepository = customerRepository;
            _creditRepository = creditRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(
            DisconnectBrokerCommand request,
            CancellationToken cancellationToken)
        {
            if (!long.TryParse(request.UserId, out var userId) ||
                !long.TryParse(request.OfferingId, out var offeringId) ||
                !long.TryParse(request.BrokerId, out var brokerId))
                return Result.Failure(OfferingErrors.InvalidUseIdError());

            /* فقط عرضه‌کننده خودش می‌تواند قطع همکاری کند */
            var customer = await _customerRepository.GetByUserIdAsync(
                UserId.From(userId), cancellationToken);

            if (customer is null)
                return Result.Failure(OfferingErrors.CustomerNotFoundError());

            var offering = await _offeringRepository.GetByIdAsync(
                OfferingId.From(offeringId), cancellationToken);

            if (offering is null)
                return Result.Failure(OfferingErrors.OfferingNotFoundByIdError(offeringId));

            if (offering.SupplierId.Value != customer.Id.Value)
                return Result.Failure(OfferingErrors.OfferingNotYoursError(offeringId));

            if (offering.SupplierBrokerId is null ||
                offering.SupplierBrokerId.Value != brokerId)
                return Result.Failure(OfferingErrors.BrokerNotAssignedError(offeringId));

            /*
             * اگر عرضه روی تابلو است (تأیید شده توسط کارگزار)، اعتبار قفل‌شده
             * کارگزار آزاد می‌شود و عرضه از تابلو حذف می‌گردد (وضعیت: کنسل).
             * اگر هنوز در انتظار تأیید کارگزار است، فقط درخواست لغو می‌شود.
             */
            if (offering.Status == OfferingStatus.PendingToBrokerApproval ||
                offering.Status == OfferingStatus.Draft ||
                offering.Status == OfferingStatus.ModificationRquirement)
            {
                var revokeRes = offering.RevokeBrokerRequest();
                if (!revokeRes.IsSuccess)
                    return revokeRes;
            }
            else if (offering.Status == OfferingStatus.Available ||
                     offering.Status == OfferingStatus.PartiallyReserved ||
                     offering.Status == OfferingStatus.ApprovedByBroker)
            {
                var credit = await _creditRepository.GetByBrokerIdAsync(
                    BrokerId.From(brokerId), cancellationToken);

                if (credit is not null)
                {
                    var unlockRes = credit.Unlock(offeringId);
                    if (!unlockRes.IsSuccess)
                        return unlockRes;
                }

                var cancelRes = offering.Cancel();
                if (!cancelRes.IsSuccess)
                    return cancelRes;
            }
            else
            {
                return Result.Failure(OfferingErrors.NotDisconnectableError(offering.Status.ToString()));
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
