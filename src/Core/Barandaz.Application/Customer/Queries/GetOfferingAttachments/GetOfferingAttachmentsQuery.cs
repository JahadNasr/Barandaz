using Barandaz.Application.DTO.Offering;
using Barandaz.Domian.Framework;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Customer.Queries.GetOfferingAttachments
{
    public class GetOfferingAttachmentsQuery : IRequest<Result<List<OfferingAttachmentDto>>>
    {
        public string OfferingId { get; set; }
    }
}
