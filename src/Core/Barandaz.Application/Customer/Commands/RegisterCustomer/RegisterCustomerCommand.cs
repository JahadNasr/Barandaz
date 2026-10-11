using Barandaz.Domian.Customer.Events;
using Barandaz.Domian.Framework;
using Barandaz.Domian.User;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Customer.Commands.RegisterCustomer
{
    public class RegisterCustomerCommand : IRequest<Result>
    {
        public long UserId { get; set; }
        public required string Name { get; set; }
        public required string LastName { get; set; }
        public required string NationalCode { get; set; }
        public CustomerRole CustomerRole { get; set; }
        public string? Email { get; set; }
    }
}
