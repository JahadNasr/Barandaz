using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Domian.Broker;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Offering;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Offerings.Commands.SelectSupplierBeoker
{
    public class SelectSupplierBeokerCommandHandler : IRequestHandler<SelectSupplierBeokerCommand, Result>
    {
        private readonly IOfferingRepository _offeringRepository;
        private readonly IBrokerRepository _brokerRepository;
        private readonly IUnitOfWork _unitOfWork;

        public SelectSupplierBeokerCommandHandler(
            IOfferingRepository offeringRepository ,
            IBrokerRepository brokerRepository , 
            IUnitOfWork unitOfWork
        )
        {
            _offeringRepository = offeringRepository;
            _brokerRepository = brokerRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(SelectSupplierBeokerCommand request, CancellationToken cancellationToken)
        {
            var brokerId = BrokerId.From(request.BrokerId);
            var offeringId = BrokerId.From(request.OfferingId);
            Domian.Broker.Broker? broekr = await _brokerRepository.GetByIdAsync(brokerId);
            if (broekr is null)
                return Result.Failure(OfferingErrors.BrokerNotFoundError());

            Domian.Offering.Offering? offering = await _offeringRepository.GetByIdAsync(OfferingId.From(request.OfferingId) , cancellationToken);
            if (offering is null)
                return Result.Failure(OfferingErrors.OfferingNotFoundError());
            if(offering.SupplierBrokerId is not null)
                return Result.Failure(OfferingErrors.OfferingAlreadyHasBrokerError());

            Result SelectResult = offering.SelectSupplierBroker(brokerId);
            if (!SelectResult.IsSuccess)
                return SelectResult;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
    }
}
