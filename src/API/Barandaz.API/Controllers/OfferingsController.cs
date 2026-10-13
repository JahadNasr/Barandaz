using Barandaz.Application.Offerings.Commands.CreateOffering;
using Barandaz.Application.Offerings.Commands.SelectSupplierBeoker;
using Barandaz.Application.Offerings.Queries.GetOfferingById;
using Barandaz.Domian.Broker;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Barandaz.API.Controllers
{
    [Route("api/[controller]")]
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
            return Ok(result);
        }

        [HttpPost("selectbroker")]
        public async Task<IActionResult> SelectBroker([FromBody] SelectSupplierBeokerCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(result);
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetOfferingByIdQuery(BrokerId.From(id)), cancellationToken);
            return Ok(result);
        }
    }
}
