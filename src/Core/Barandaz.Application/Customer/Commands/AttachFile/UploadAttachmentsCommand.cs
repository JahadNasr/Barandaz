using Barandaz.Domian.Framework;
using Barandaz.Domian.Offering;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Customer.Commands.AttachFile
{
    public class UploadAttachmentsCommand : IRequest<Result>
    {
        public string OfferingId { get; set; }
        public List<IFormFile> Files { get; set; }
    }
}
