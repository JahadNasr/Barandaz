using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.DTO.Customer;
using Barandaz.Application.IRepositories;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Offering;
using Barandaz.Domian.User;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Broker.Commands.SendRequestToModification
{
    public class SendRequestToModificationCommandHandler : IRequestHandler<SendRequestToModificationCommand, Result>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IBrokerRepository _brokerRepository;
        private readonly IOfferingRepository _offeringRepository;
        private readonly IUnitOfWork _unitOfWork;
        public SendRequestToModificationCommandHandler(
            ICustomerRepository customerRepository,
            IBrokerRepository brokerRepository ,
            IUnitOfWork unitOfWork ,
            IOfferingRepository offeringRepository
            )
        {
            _customerRepository = customerRepository;
            _unitOfWork = unitOfWork;
            _brokerRepository = brokerRepository;
            _offeringRepository = offeringRepository;
        }

        public async Task<Result> Handle(SendRequestToModificationCommand request, CancellationToken cancellationToken)
        {
            if (
                !long.TryParse(request.Broker_UserId, out long userId) 
                || !long.TryParse(request.SupplierId, out long supplierId)
                || !long.TryParse(request.OfferingId, out long offeringId)
                )
                return Result.Failure(BrokerErrors.UserNotFoundError());

            Domian.Broker.Broker? broker = await _brokerRepository.GetByUserIdAsync(UserId.From(userId), cancellationToken);
            if(broker is null)
                return Result.Failure(BrokerErrors.UserNotFoundError());

            Domian.Customer.Customer? customer = await _customerRepository.GetByIdAsync(CustomerId.From(supplierId), cancellationToken);
            if(customer is null)
                return Result.Failure(BrokerErrors.UserNotFoundError());
            Domian.Offering.Offering? offering = await _offeringRepository.GetByIdAsync(OfferingId.From(offeringId), cancellationToken);
            if(offering is null)
                return Result.Failure(BrokerErrors.OfferingNotFoundError());

            if(offering.SupplierId != customer.Id || offering.SupplierBrokerId != broker.Id)
                return Result.Failure(BrokerErrors.OfferingNotFoundError());

            if(string.IsNullOrWhiteSpace(request.Message))
                return Result.Failure(BrokerErrors.EmptyMessageError());

            Result offeringRes = offering.SendToModifacation(message: request.Message);
            if(!offeringRes.IsSuccess)
                return Result.Failure(offeringRes.Error);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
    }
}
