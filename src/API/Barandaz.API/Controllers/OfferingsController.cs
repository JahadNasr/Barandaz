using Barandaz.Application.Customer.Commands.AttachFile;
using Barandaz.Application.Customer.Queries.GetOfferingAttachments;
using Barandaz.Application.Offerings.Commands.CreateOffering;
using Barandaz.Application.Offerings.Commands.ModifyOffering;
using Barandaz.Application.Offerings.Commands.SelectSupplierBeoker;
using Barandaz.Application.Offerings.Commands.SendOfferingRequestToBroker;
using Barandaz.Application.Offerings.Queries.GetOfferingById;
using Barandaz.Application.Transactions.PurchaseFlow;
using Barandaz.Domian.Broker;
using Barandaz.Domian.Offering;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Barandaz.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class OfferingsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OfferingsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOfferingCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return result.IsSuccess ?  Ok(result.Value) : BadRequest(result.Error);
        }

        [HttpPost("selectbroker")]
        public async Task<IActionResult> SelectBroker([FromBody] SelectSupplierBeokerCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(result);
        }
        [HttpPost("request/broker")]
        public async Task<IActionResult> RequestToBroker([FromBody] SendOfferingRequestToBrokerCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(result);
        }

        [HttpPost("offering/modify")]
        public async Task<IActionResult> ModifyOffering([FromBody] ModifyOfferingCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(result);
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetOfferingByIdQuery(OfferingId.From(id)), cancellationToken);
            return Ok(result);
        }

        [HttpPost("offering/attachment")]
        public async Task<IActionResult> UploadAttachments([FromForm] UploadAttachmentsCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(result);
        }
        // مرحله ۱ خرید دو مرحله‌ای: ثبت درخواست خرید توسط مشتری
        [HttpPost("{id:long}/purchase-requests")]
        public async Task<IActionResult> SubmitPurchaseRequest(long id, [FromBody] SubmitPurchaseRequestBody body, CancellationToken ct)
        {
            var command = new SubmitPurchaseRequestCommand(body.UserId, id, body.Quantity, body.BrokerId);
            var result = await _mediator.Send(command, ct);
            return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
        }

        [HttpGet("attachments/{offeringId:long}")]
        public async Task<IActionResult> UploadAttachments([FromRoute] GetOfferingAttachmentsQuery command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(result);
        }
    }

    // بدنه درخواست خرید از فرانت
    public class SubmitPurchaseRequestBody
    {
        public string UserId { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public long BrokerId { get; set; }
    }
}
