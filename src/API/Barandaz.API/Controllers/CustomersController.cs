using Barandaz.Application.Customer.Commands.ConfirmBankAccount;
using Barandaz.Application.Customer.Commands.RegisterCustomer;
using Barandaz.Application.Customer.Commands.SetBankAccount;
using Barandaz.Domian.Framework;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Barandaz.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CustomersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> RegisterCustomer([FromBody] RegisterCustomerCommand command)
        {
            Result res = await _mediator.Send(command);

            return res.IsSuccess ? Ok() : BadRequest(res.Error);
        }


        [HttpPost("bankaccount")]
        public async Task<IActionResult> SetBankAccount([FromBody] SetBankAccountCommand command)
        {
            Result res = await _mediator.Send(command);

            return res.IsSuccess ? Ok() : BadRequest(res.Error);
        }

        [HttpPost("confirmbankaccount")]
        public async Task<IActionResult> ConfirmBankAccount([FromBody] ConfirmBankAccountCommand command)
        {
            Result res = await _mediator.Send(command);

            return res.IsSuccess ? Ok() : BadRequest(res.Error);
        }
    }
}
