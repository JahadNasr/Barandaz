using Barandaz.Domian.Broker;
using Barandaz.Domian.Framework;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Broker.Commands.RegisterBroker
{
    public class RegisterBrokerCommand : IRequest<Result<long>>
    {
        public string UserId { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string FatherName { get; set; }
        public string NationalCode { get; set; }
        public string PhoneNumber { get; set; }
        public string? LandlinePhone { get; set; }
        public string BrokerProvince { get; set; }
        public string BrokerCity { get; set; }
        public string BrokerAddress { get; set; }
        public BrokerNatualStatus status { get; set; }
        public DateTime BornDate { get; set; }

        // فیلدهای شخص حقوقی (الزامی وقتی status == Legal)
        public string? CompanyName { get; set; }
        public string? CompanyRegisterNumber { get; set; }
        public string? CompanyNationalId { get; set; }
    }
}
