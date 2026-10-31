using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.Customer;
using Barandaz.Application.Customer.Commands;
using Barandaz.Application.DTO.Customer;
using Barandaz.Application.Framework.Commands;
using Barandaz.Application.IRepositories;
using Barandaz.Domian.Common;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Offering;
using Barandaz.Domian.Product;
using Barandaz.Domian.User;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Offerings.Commands.CreateOffering
{
    public class CreateOfferingCommandHandler : IRequestHandler<CreateOfferingCommand, Result<long>>
    {
        private readonly IOfferingRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICustomerRepository _customerRepository;
        private readonly ICurrentUserService _currentUser;
        private readonly IDateTimeProvider _dateTime;
        private readonly IIdGenerator<long> _idGenerator;

        public CreateOfferingCommandHandler(
            ICustomerRepository customerRepository ,
            IOfferingRepository repository,
            ICurrentUserService currentUser,
            IDateTimeProvider dateTime,
            IUnitOfWork unitOfWork, 
            IIdGenerator<long> idGenerator)
        {
            _repository = repository;
            _currentUser = currentUser;
            _dateTime = dateTime;
            _idGenerator = idGenerator;
            _unitOfWork = unitOfWork;
            _customerRepository = customerRepository;
        }

        public async Task<Result<long>> Handle(CreateOfferingCommand command, CancellationToken ct)
        {

            if (!long.TryParse(command.UserId, out var userId))
                return Result.Failure<long>(OfferingErrors.InvalidUseIdError());
            Domian.Customer.Customer? customer = await _customerRepository.GetByUserIdAsync(UserId.From(userId));
            if (customer is null)
                return Result.Failure<long>(OfferingErrors.CustomerNotFoundError());
            if (customer.Role is Domian.Customer.Events.CustomerRole.Buyer)
                return Result.Failure<long>(OfferingErrors.CustomerIsNotSellerError());

            var id = _idGenerator.GetId();

            var qualityGrade = QualityGrade.Create(
                command.QualityStandardId,
                command.QualityGradeName
            );

            var totalWeight = Weight.Create(command.totalWeight);
            var minimumOrderWeight = Weight.Create(command.MinOrderQuantity);
            if(!long.TryParse(command.ProductId, out var productId))
                return Result.Failure<long>(OfferingErrors.InvalidIdError());
            var productType = ProductType.Create(productId, command.ProductTypeName);
            var deliveryLocation = Address.Create(command.DeliveryProvince, command.DeliveryCity, command.DeliveryAddress);
          

            var basePrice = Money.Create(command.BasePrice);
            var offering = Offering.Create(
               OfferingId.From(id) ,
               CustomerId.From(customer.Id.Value) ,
               ProductId.From(productId) ,
               qualityGrade , 
               command.PackageTypeId ,
               totalWeight ,
               minimumOrderWeight ,
               basePrice , 
               command.deliveryTimeInDays , 
               deliveryLocation ,
               command.Channel ,
               productType
            );

         
           
            await _repository.AddAsync(offering, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success<long>(offering.Id.Value);
        }
    }
}
