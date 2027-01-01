using Barandaz.Application.Broker.Commands.ApproveOfferingResquest;
using Barandaz.Application.Broker.Commands.IncreaseBrokerCredit;
using Barandaz.Application.Broker.Commands.RegisterBroker;
using Barandaz.Application.Broker.Commands.SendRequestToModification;
using Barandaz.Application.Broker.Queries.GetBrokerOfferings;
using Barandaz.Application.Broker.Queries.GetBrokerProfile;
using Barandaz.Application.Broker.Queries.GetBrokersLsit;
using Barandaz.Application.Broker.Queries.GetOfferingRequests;
using Barandaz.Application.DTO.Broker;
using Barandaz.Application.Transactions.PurchaseFlow;
using Barandaz.Domian.Framework;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Barandaz.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class BrokersController : ControllerBase
    {
        private readonly IMediator _mediator;
        public BrokersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> RegisterBroker([FromBody] RegisterBrokerCommand command , CancellationToken ct)
        {
            Result<long> res = await _mediator.Send(command, ct);
            return res.IsSuccess ? Ok(res.Value.ToString()) : BadRequest(res.Error);
        }

        [HttpPost("requests/approve")]
        public async Task<IActionResult> ApproveOfferingRequest([FromBody] ApproveOfferingRequestCommand command , CancellationToken ct)
        {
            Result res = await _mediator.Send(command, ct);
            return res.IsSuccess ? Ok(res) : BadRequest(res.Error);
        }

        [HttpPost("credit/increase")]
        public async Task<IActionResult> IncreaseCredit([FromBody] IncreaseBrokerCreditCommand command , CancellationToken ct)
        {
            Result res = await _mediator.Send(command, ct);
            return res.IsSuccess ? Ok(res) : BadRequest(res.Error);
        }

        [HttpPost("modification")]
        public async Task<IActionResult> SendToModification([FromBody] SendRequestToModificationCommand command , CancellationToken ct)
        {
            Result res = await _mediator.Send(command, ct);
            return res.IsSuccess ? Ok(res) : BadRequest(res.Error);
        }

        [HttpGet("requests")]
        public async Task<IActionResult> OfferingRequests([FromQuery] GetOfferingRequestsQuery command , CancellationToken ct)
        {
            Result<ICollection<OfferingRequestDto>> res = await _mediator.Send(command, ct);
            return res.IsSuccess ? Ok(res.Value) : BadRequest(res.Error);
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetBrokerProfile([FromQuery] GetBrokerProfileQuery command , CancellationToken ct)
        {
            Result<BrokerProfileDto> res = await _mediator.Send(command, ct);
            return res.IsSuccess ? Ok(res.Value) : BadRequest(res.Error);
        }

        [HttpGet("offerings")]
        public async Task<IActionResult> GetBrokerOfferings([FromQuery] GetBrokerOfferingsQuery command , CancellationToken ct)
        {
            Result<List<BrokerOfferingDto>> res = await _mediator.Send(command, ct);
            return res.IsSuccess ? Ok(res.Value) : BadRequest(res.Error);
        }

        // کارتابل درخواست‌های خرید کارگزار
        [HttpGet("purchase-requests")]
        public async Task<IActionResult> GetPurchaseRequests([FromQuery] string UserId, CancellationToken ct)
        {
            var result = await _mediator.Send(new GetBrokerPurchaseRequestsQuery(UserId), ct);
            return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
        }

        // مرحله ۲ خرید: تایید کارگزار = قفل اعتبار + رزرو وزن + کد رهگیری
        [HttpPost("purchase-requests/approve")]
        public async Task<IActionResult> ApprovePurchaseRequest([FromBody] ApprovePurchaseRequestBody body, CancellationToken ct)
        {
            var command = new ApprovePurchaseRequestCommand(body.UserId, body.TransactionId);
            var result = await _mediator.Send(command, ct);
            return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
        }

        // رد درخواست خرید (بدون قفل اعتبار)
        [HttpPost("purchase-requests/reject")]
        public async Task<IActionResult> RejectPurchaseRequest([FromBody] RejectPurchaseRequestBody body, CancellationToken ct)
        {
            var command = new RejectPurchaseRequestCommand(body.UserId, body.TransactionId, body.Reason ?? string.Empty);
            var result = await _mediator.Send(command, ct);
            return result.IsSuccess ? Ok() : BadRequest(result.Error);
        }

        [HttpGet]
        public async Task<IActionResult> GetBrokers(CancellationToken ct)
        {
            Result<List<BrokerDto>> res = await _mediator.Send(new GetBrokersListQuery(), ct);
            return res.IsSuccess ? Ok(res.Value) : BadRequest(res.Error);
        }
    }

    // بدنه‌های درخواست‌های خرید کارگزار
    public class ApprovePurchaseRequestBody
    {
        public string UserId { get; set; } = string.Empty;
        public long TransactionId { get; set; }
    }

    public class RejectPurchaseRequestBody
    {
        public string UserId { get; set; } = string.Empty;
        public long TransactionId { get; set; }
        public string? Reason { get; set; }
    }
}
