using Barandaz.Application.Broker.Commands.RegisterBroker;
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
            return res.IsSuccess ? Ok(res.Value) : BadRequest(res.Error);
        }
        [HttpGet("requests")]
        public async Task<IActionResult> OfferingRequests([FromQuery] GetOfferingRequestsQuery command , CancellationToken ct)
        {
            Result<ICollection<OfferingRequestDto>> res = await _mediator.Send(command, ct);
            return res.IsSuccess ? Ok(res.Value) : BadRequest(res.Error);
        }
    }
}
