using Barandaz.Application.Customer.Commands.AttachFile;
using Barandaz.Application.Customer.Queries.GetOfferingAttachments;
using Barandaz.Application.Offerings.Commands.CreateOffering;
using Barandaz.Application.Offerings.Commands.ModifyOffering;
using Barandaz.Application.Offerings.Commands.SelectSupplierBeoker;
using Barandaz.Application.Offerings.Commands.SendOfferingRequestToBroker;
using Barandaz.Application.Offerings.Commands.DisconnectBroker;
using Barandaz.Application.Transactions.Purchase.CreatePurchaseRequest;
using Barandaz.Application.Offerings.Queries.GetOfferingById;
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

        /// <summary>
        /// مرحله ۱ خرید دو مرحله‌ای: ثبت درخواست خرید توسط خریدار
        /// (تأیید نهایی توسط کارگزار انتخابی خریدار انجام می‌شود)
        /// </summary>
        [HttpPost("{offeringId:long}/purchase-requests")]
        public async Task<IActionResult> CreatePurchaseRequest(
            long offeringId,
            [FromBody] CreatePurchaseRequestCommand command,
            CancellationToken cancellationToken)
        {
            command.OfferingId = offeringId.ToString();

            var result = await _mediator.Send(command, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
        }

        /// <summary>
        /// قطع همکاری با کارگزار عرضه (کنسلی عرضه / لغو درخواست کارگزار)
        /// </summary>
        [HttpPost("{offeringId:long}/disconnect-broker")]
        public async Task<IActionResult> DisconnectBroker(
            long offeringId,
            [FromBody] DisconnectBrokerCommand command,
            CancellationToken cancellationToken)
        {
            command.OfferingId = offeringId.ToString();

            var result = await _mediator.Send(command, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result.Error);
        }

        [HttpPost("offering/attachment")]
        public async Task<IActionResult> UploadAttachments([FromForm] UploadAttachmentsCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(result);
        }
        [HttpGet("attachments/{offeringId:long}")]
        public async Task<IActionResult> UploadAttachments([FromRoute] GetOfferingAttachmentsQuery command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(result);
        }
    }
}
