using Barandaz.Application.Customer.Commands.ConfirmBankAccount;
using Barandaz.Application.Customer.Commands.RegisterCustomer;
using Barandaz.Application.Customer.Commands.SetBankAccount;
using Barandaz.Application.Customer.Queries.GetCustomerActiveOfferings;
using Barandaz.Application.Customer.Queries.GetCustomerBalenceQuery;
using Barandaz.Application.Customer.Queries.GetCustomerModificationRequirementOfferings;
using Barandaz.Application.Customer.Queries.GetCustomerOfferingById;
using Barandaz.Application.Customer.Queries.GetCustomerOfferings;
using Barandaz.Application.Customer.Queries.GetCustomerProfile;
using Barandaz.Application.Customer.Queries.GetCustomerWallet;
using Barandaz.Application.DTO.Customer;
using Barandaz.Application.Offerings.Queries.Common;
using Barandaz.Domian.Framework;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OfferingDto = Barandaz.Application.DTO.Offering.OfferingDto;

namespace Barandaz.API.Controllers
{
    [Route("[controller]")]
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

        [HttpGet("offerings")]
        public async Task<IActionResult> GetCustomerOfferings([FromQuery] GetCustomerOfferingsQuery query)
        {
            Result<List<CustomerOfferingDto>> res = await _mediator.Send(query);

            return res.IsSuccess ? Ok(res.Value) : BadRequest(res.Error);
        }

        [HttpGet("offering")]
        public async Task<IActionResult> GetOfferingById([FromQuery] GetCustomerOfferingByIdQuery query)
        {
            Result<OfferingDto> res = await _mediator.Send(query);

            return res.IsSuccess ? Ok(res.Value) : BadRequest(res.Error);
        }

        [HttpGet("wallet")]
        public async Task<IActionResult> GetCustomerWallet([FromQuery] GetCustomerWalletQuery query)
        {
            Result<CustomerWalletDto> res = await _mediator.Send(query);

            return res.IsSuccess ? Ok(res.Value) : BadRequest(res.Error);
        }

        [HttpGet("offerings/active")]
        public async Task<IActionResult> GetCustomerActiveOfferings([FromQuery] GetCustomerActiveOfferingsQuery query)
        {
            Result<List<CustomerOfferingDto>> res = await _mediator.Send(query);

            return res.IsSuccess ? Ok(res.Value) : BadRequest(res.Error);
        }

        [HttpGet("offerings/modification")]
        public async Task<IActionResult> GetCustomerModificationRequirementOfferings([FromQuery] GetCustomerModificationRequirementOfferingsQuery query)
        {
            Result<List<CustomerModificationRequirementOfferingsDto>> res = await _mediator.Send(query);

            return res.IsSuccess ? Ok(res.Value) : BadRequest(res.Error);
        }

        [HttpGet("balence")]
        public async Task<IActionResult> GetCustomerBalence([FromQuery] GetCustomerBalenceQuery query)
        {
            Result<CustomerBalanceDto> res = await _mediator.Send(query);

            return res.IsSuccess ? Ok(res.Value) : BadRequest(res.Error);
        }

        /// <summary>خریدهای من — درخواست‌های خرید ثبت‌شده مشتری</summary>
        [HttpGet("purchases")]
        public async Task<IActionResult> GetCustomerPurchases(
            [FromQuery] Barandaz.Application.Transactions.Purchase.GetCustomerPurchases.GetCustomerPurchasesQuery query,
            CancellationToken ct)
        {
            var res = await _mediator.Send(query, ct);
            return res.IsSuccess ? Ok(res.Value) : BadRequest(res.Error);
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetCustomerProfile([FromQuery] GetCustomerProfileQuery query)
        {
            Result<CustomerProfileDto> res = await _mediator.Send(query);

            return res.IsSuccess ? Ok(res.Value) : BadRequest(res.Error);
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
