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

namespace Barandaz.Application.Offerings.Commands.SendOfferingRequestToBroker
{
    public class SendOfferingRequestToBrokerCommandHandler : IRequestHandler<SendOfferingRequestToBrokerCommand, Result>
    {
        private readonly IOfferingRepository _offeringRepository;
        private readonly IBrokerRepository _brokerRepository;
        private readonly IUnitOfWork _unitOfWork;
        public SendOfferingRequestToBrokerCommandHandler(
            IOfferingRepository offeringRepository
            , IBrokerRepository brokerRepository
            , IUnitOfWork unitOfWork
        )
        {
            _offeringRepository = offeringRepository;
            _brokerRepository = brokerRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<Result> Handle(SendOfferingRequestToBrokerCommand request, CancellationToken cancellationToken)
        {
            if (!long.TryParse(request.BrokerId, out var brokerId) || !long.TryParse(request.OfferingId, out var offeringId))
                return Result.Failure(OfferingErrors.InvalidIdError());
            Offering? offering = await _offeringRepository.GetByIdAsync(OfferingId.From(offeringId) , cancellationToken);
            if (offering is null)
                return Result.Failure(OfferingErrors.OfferingNotFoundError());
            Domian.Broker.Broker? broker = await _brokerRepository.GetByIdAsync(BrokerId.From(brokerId) , cancellationToken);
            if (broker is null)
                return Result.Failure(OfferingErrors.BrokerNotFoundError());

            Result res = offering.RequestSupplierBroker(broker.Id);

            if (res.IsFailure)
                return res;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
