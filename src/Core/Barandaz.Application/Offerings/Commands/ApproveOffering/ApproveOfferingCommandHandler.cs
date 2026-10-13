using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.Framework.Commands;
using Barandaz.Application.Offerings.Queries.Common;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Offering;
using MediatR;

namespace Barandaz.Application.Offerings.Commands.ApproveOffering
{

    public sealed class ApproveOfferingCommandHandler : ICommandHandler<ApproveOfferingCommand>
    {
        private readonly IOfferingRepository _offeringRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ApproveOfferingCommandHandler(
            IOfferingRepository offeringRepository,
            IUnitOfWork unitOfWork)
        {
            _offeringRepository = offeringRepository;
            _unitOfWork = unitOfWork;
        }

   
        public async Task<Result> Handle(ApproveOfferingCommand request, CancellationToken cancellationToken)
        {
            var offering = await _offeringRepository.GetByIdAsync(OfferingId.From(request.OfferingId), cancellationToken);

            if (offering is null)
                return Result.Failure(OfferingErrors.OfferingNotFoundError());

            offering.Approve(request.BrokerId);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }

       
    }

}

