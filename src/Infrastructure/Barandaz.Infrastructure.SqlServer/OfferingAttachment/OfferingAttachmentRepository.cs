using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.DTO.Offering;
using Barandaz.Domian.Offering;
using Barandaz.Infrastructure.SqlServer.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.SqlServer.OfferingAttachment
{
    public class OfferingAttachmentRepository : IOfferingAttachmentRepository
    {
        private readonly BarandazDbContext _context;
        public OfferingAttachmentRepository(BarandazDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Domian.Offering.OfferingAttachment entity, CancellationToken ct = default) =>
            await _context.OfferingAttachments.AddAsync(entity , ct);

        public async Task<Domian.Offering.OfferingAttachment?> GetByIdAsync(long id, CancellationToken ct = default) =>
            await _context.OfferingAttachments.SingleOrDefaultAsync(x => x.Id == id);

        public async Task<List<OfferingAttachmentDto>> GetFilesAsync(OfferingId offeringId) =>
            await _context.OfferingAttachments
            .AsNoTracking()
            .Where(x => x.OfferingId == offeringId)
            .Select(x => new OfferingAttachmentDto
            {
                Id = x.Id.ToString(),
                FileName = x.FileName,
                FileSize = x.FileSize,
                OfferingId = x.OfferingId.Value.ToString(),
                UploadedAt = x.UploadedAt
            })
            .ToListAsync();


        public void Remove(Domian.Offering.OfferingAttachment entity) =>
            _context.OfferingAttachments.Remove(entity);

        public void Update(Domian.Offering.OfferingAttachment entity) =>
            _context.OfferingAttachments.Update(entity);
    }
}
