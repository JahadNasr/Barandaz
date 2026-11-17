using Barandaz.Application.DTO.Offering;
using Barandaz.Domian.Offering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Contract.Persistence.IRepositories
{
    public interface IOfferingAttachmentRepository : IRepository<OfferingAttachment , long>
    {
        Task<List<OfferingAttachmentDto>> GetFilesAsync(OfferingId offeirngId);
    }
}
