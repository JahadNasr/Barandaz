using Barandaz.Application.Broker.Commands.ApproveOfferingResquest;
using Barandaz.Application.Broker.Commands.IncreaseBrokerCredit;
using Barandaz.Application.Broker.Commands.RegisterBroker;
using Barandaz.Application.Broker.Commands.SendRequestToModification;
using Barandaz.Application.Broker.Queries.GetBrokerOfferings;
using Barandaz.Application.Broker.Queries.GetBrokerProfile;
using Barandaz.Application.Broker.Queries.GetBrokersLsit;
using Barandaz.Application.Broker.Queries.GetOfferingRequests;
using Barandaz.Application.DTO.Broker;
using Barandaz.Domian.Framework;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Barandaz.API.Controllers
{
    [Route("api/[controller]")]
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

        [HttpGet]
        public async Task<IActionResult> GetBrokers(CancellationToken ct)
        {
            Result<List<BrokerDto>> res = await _mediator.Send(new GetBrokersListQuery(), ct);
            return res.IsSuccess ? Ok(res.Value) : BadRequest(res.Error);
        }
    }
}
