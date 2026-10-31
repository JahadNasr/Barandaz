using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.Customer;
using Barandaz.Application.Customer.Queries.GetCustomerOfferingById;
using Barandaz.Application.IRepositories;
using Barandaz.Application.Offerings.Commands.SendOfferingRequestToBroker;
using Barandaz.Domian.Broker;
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

namespace Barandaz.Application.Offerings.Commands.ModifyOffering
{
    public class ModifyOfferingCommandHandler : IRequestHandler<ModifyOfferingCommand, Result>
    {
        private readonly IMediator _mediator;
        private readonly ICustomerRepository _customerRepository;
        private readonly IOfferingRepository _offeringRepository;
        private readonly IBrokerRepository _brokerRepository;
        private readonly IUnitOfWork _unitOfWork;
        public ModifyOfferingCommandHandler(IMediator mediator , IBrokerRepository brokerRepository , ICustomerRepository customerRepository, IOfferingRepository offeringRepository , IUnitOfWork unitOfWork
            )
        {
            _mediator = mediator;
            _brokerRepository = brokerRepository;
            _customerRepository = customerRepository;
            _offeringRepository = offeringRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<Result> Handle(ModifyOfferingCommand request, CancellationToken cancellationToken)
        {
            if (
                !long.TryParse(request.UserId, out var userId)
                || !long.TryParse(request.OfferingId, out long offeringId)
                || !long.TryParse(request.BrokerId, out long brokerId)
                )
                return Result.Failure(OfferingErrors.InvalidUseIdError());

            Domian.Customer.Customer? customer = await _customerRepository.GetByUserIdAsync(UserId.From(userId), cancellationToken);
            if (customer is null)
                return Result.Failure(CustomerErrors.CustomerNotFoundError());

            Domian.Broker.Broker? broker = await _brokerRepository.GetByIdAsync(BrokerId.From(brokerId), cancellationToken);
            if (broker is null)
                return Result.Failure(CustomerErrors.CustomerNotFoundError());

            Domian.Offering.Offering? offering = await _offeringRepository.GetByIdAsync(OfferingId.From(offeringId), cancellationToken);
            if (offering is null)
                return Result.Failure(CustomerErrors.OfferingNotFoundError());

            if (offering.SupplierId != customer.Id)
                return Result.Failure(CustomerErrors.OfferingNotFoundError());

            Result modify = offering.Modify(Money.Create(request.BasePrice), Weight.Create(request.TotalWigth)
                , Weight.Create(request.MinOrder), request.DeliveyDays);
            if (!modify.IsSuccess)
                return modify;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            Result sendToBroker = await _mediator.Send(new SendOfferingRequestToBrokerCommand 
            { BrokerId = brokerId.ToString() , OfferingId = offeringId.ToString()});

            return sendToBroker;
        }
    }
}
