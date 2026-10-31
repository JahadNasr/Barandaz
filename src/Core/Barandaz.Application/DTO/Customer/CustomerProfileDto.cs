using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.DTO.Customer
{
    public class CustomerProfileDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string NationalCode { get; set; }
        public string Email { get; set; }
        public string CustomerRole { get; set; }
        public string CustomerStatus { get; set; }
        public string CreatedAt { get; set; }
    }
}
