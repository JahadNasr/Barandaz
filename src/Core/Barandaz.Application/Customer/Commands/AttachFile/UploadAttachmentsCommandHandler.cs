using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.FileService;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Offering;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Customer.Commands.AttachFile
{
    internal class UploadAttachmentsCommandHandler : IRequestHandler<UploadAttachmentsCommand, Result>
    {
        private readonly IOfferingAttachmentRepository _attachRepo;
        private readonly IOfferingRepository _offeringRepo;
        private readonly IFileService _fileService;
        private readonly IUnitOfWork _unitOfWork;
        public UploadAttachmentsCommandHandler(IOfferingAttachmentRepository offeringAttachmentRepository , IFileService fileService, IUnitOfWork unitOfWork , IOfferingRepository offeringRepository)
        {
            _attachRepo = offeringAttachmentRepository;
            _fileService = fileService;
            _unitOfWork = unitOfWork;
            _offeringRepo = offeringRepository;
        }
        public async Task<Result> Handle(UploadAttachmentsCommand request, CancellationToken cancellationToken)
        {
            if (!long.TryParse(request.OfferingId, out long offeringId))
                return Result.Failure(CustomerErrors.InvalidIdError());

            Domian.Offering.Offering? offering = await _offeringRepo.GetByIdAsync(OfferingId.From(offeringId));
            if (offering is null)
                return Result.Failure(CustomerErrors.OfferingNotFoundError());

            List<string> savedFiles = new List<string>();
            for(int i = 0; i< request.Files.Count; i++)
            {
                try
                {
                    var storageResult = await _fileService.SaveAsync(request.Files[i], cancellationToken);
                    savedFiles.Add(storageResult.filePath);
                    await _attachRepo.AddAsync(new Domian.Offering.OfferingAttachment
                    {
                        OfferingId = offering.Id,
                        FileName = request.Files[i].FileName,
                        StoredFileName = storageResult.storedFileName,
                        FilePath = storageResult.filePath,
                        FileSize = request.Files[i].Length,
                        UploadedAt = DateTime.UtcNow
                    }, cancellationToken);
                }
                catch (Exception ex)
                {
                    foreach (var filePath in savedFiles)
                    {
                        await _fileService.DeleteFileAsync(filePath, cancellationToken);
                    }
                    return Result.Failure(CustomerErrors.FileStorageError());
                }
            }
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
    }
}
