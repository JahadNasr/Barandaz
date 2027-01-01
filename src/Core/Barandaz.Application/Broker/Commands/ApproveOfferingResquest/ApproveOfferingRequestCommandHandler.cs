using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.DTO.Broker;
using Barandaz.Domian.Common;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Offering;
using Barandaz.Domian.User;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Broker.Commands.ApproveOfferingResquest
{
    public class ApproveOfferingRequestCommandHandler : IRequestHandler<ApproveOfferingRequestCommand, Result>
    {
        private readonly IOfferingRepository _offeringRepository;
        private readonly IBrokerCreditRepositpory _creditRepository;
        private readonly IBrokerRepository _brokerRepository;
        private readonly IUnitOfWork _unitOfWork;
        public ApproveOfferingRequestCommandHandler(
            IOfferingRepository offeringRepository,
            IBrokerRepository brokerRepository,
            IBrokerCreditRepositpory brokerCreditRepositpory , 
            IUnitOfWork unitOfWork
            )
        {
            _offeringRepository = offeringRepository;
            _brokerRepository = brokerRepository;
            _creditRepository = brokerCreditRepositpory;
            _unitOfWork = unitOfWork;
        }
        public async Task<Result> Handle(ApproveOfferingRequestCommand request, CancellationToken cancellationToken)
        {
            if (!long.TryParse(request.UserId, out long userId) || !long.TryParse(request.OfferingId, out long offeringId))
                return Result.Failure(BrokerErrors.UserNotFoundError());
            Domian.Broker.Broker? broker = await _brokerRepository.GetByUserIdAsync(UserId.From(userId), cancellationToken);
            if (broker is null)
                return Result.Failure(BrokerErrors.UserNotFoundError());

            Domian.Offering.Offering? offering = await _offeringRepository.GetByIdAsync(OfferingId.From(offeringId));
            if(offering is null)
                return Result.Failure(BrokerErrors.OfferingNotFoundError());

            var credit = await _creditRepository.GetByBrokerIdAsync(broker.Id, cancellationToken);
            if (credit is null)
                return Result.Failure(BrokerErrors.CreditNotFoundError());

            Result lockedRes = credit.Lock(offeringId , Money.Create(offering.BasePrice.Amount * offering.TotalWeight.Value));
            if (!lockedRes.IsSuccess)
                return lockedRes;

            Result selectBrokerRes = offering.SelectSupplierBroker(broker.Id);
            if (!selectBrokerRes.IsSuccess)
                return selectBrokerRes;

            // قاعده طلایی: تایید کارگزار = قفل اعتبار + رفتن عرضه روی تابلو
            // زمان پایان حراج: ۷ روز پیش‌فرض (در آینده از تنظیمات محصول خوانده می‌شود)
            Result publishRes = offering.PublishToBoard(DateTimeOffset.UtcNow.AddDays(7));
            if (!publishRes.IsSuccess)
                return publishRes;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
    }
}
