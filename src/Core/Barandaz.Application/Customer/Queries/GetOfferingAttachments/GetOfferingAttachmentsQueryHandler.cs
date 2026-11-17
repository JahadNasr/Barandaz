using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.DTO.Offering;
using Barandaz.Application.FileService;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Offering;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Customer.Queries.GetOfferingAttachments
{
    public class GetOfferingAttachmentsQueryHandler : IRequestHandler<GetOfferingAttachmentsQuery, Result<List<OfferingAttachmentDto>>>
    {
        private readonly IOfferingAttachmentRepository _attachRepo;
        private readonly IOfferingRepository _offeringRepo;
        private readonly IUnitOfWork _unitOfWork;
        public GetOfferingAttachmentsQueryHandler(IOfferingAttachmentRepository offeringAttachmentRepository, IUnitOfWork unitOfWork, IOfferingRepository offeringRepository)
        {
            _attachRepo = offeringAttachmentRepository;
            _unitOfWork = unitOfWork;
            _offeringRepo = offeringRepository;
        }
        public async Task<Result<List<OfferingAttachmentDto>>> Handle(GetOfferingAttachmentsQuery request, CancellationToken cancellationToken)
        {
            if (!long.TryParse(request.OfferingId, out long offeringId))
                return Result.Failure<List<OfferingAttachmentDto>>(CustomerErrors.InvalidIdError());

            Domian.Offering.Offering? offering = await _offeringRepo.GetByIdAsync(OfferingId.From(offeringId));
            if (offering is null)
                return Result.Failure<List<OfferingAttachmentDto>>(CustomerErrors.OfferingNotFoundError());

            return Result.Success(await _attachRepo.GetFilesAsync(offering.Id));
        }
    }
}
