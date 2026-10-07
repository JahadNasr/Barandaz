using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.IRepositories;
using Barandaz.Domian.Common;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Supply;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Customer.Commands.SupplyRequest
{
    public class SupplyRequestCommandHandler : IRequestHandler<SupplyRequestCommand, Result>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly ISupplyRepository _supplyRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IIdGenerator<long> _idGenerator;
        public SupplyRequestCommandHandler
        (
            ICustomerRepository customerRepository , 
            ISupplyRepository supplyRepository,
            IUnitOfWork unitOfWork ,
            IIdGenerator<long> idGenerator
        )
        {
            _customerRepository = customerRepository;
            _supplyRepository = supplyRepository;
            _unitOfWork = unitOfWork;
            _idGenerator = idGenerator;
        }

        public async Task<Result> Handle(SupplyRequestCommand request, CancellationToken ct)
        {
            if (request == null)
                return Result.Failure(CustomerErrors.RequestNullError());
            if(request.CustomerId <= 0)
                return Result.Failure(CustomerErrors.InvalidIdError());
            if(request.MinOrder <= 0)
                return Result.Failure(CustomerErrors.InvalidMinOrderError());
            if(request.ExpireMonthCount <= 0)
                return Result.Failure(CustomerErrors.InvalidExpireDateError());
            if(request.DeliveryMonthCount <= 0)
                return Result.Failure(CustomerErrors.InvalidDeliveryDateError());

            Domian.Customer.Customer? customer = await _customerRepository.GetByIdAsync(CustomerId.From(request.CustomerId) , ct);
            if(customer is null)
                return Result.Failure(CustomerErrors.CustomerNotFoundError());
            if (customer.Status is not CustomerStatus.Approved)
                return Result.Failure(CustomerErrors.CustomerNotApprovedError(request.CustomerId));

            Result<Supply> result = Supply.Create
            (
                SupplyId.From(_idGenerator.GetId()) , 
                request.CustomerId , 
                request.MinOrder ,
                request.Description , 
                request.ExpireMonthCount , 
                request.DeliveryMonthCount , 
                request.Address , 
                request.Items
            );

            if (!result.IsSuccess)
                return result;

            await _supplyRepository.AddAsync(result.Value , ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success();
        }
    }
}
