using Barandaz.Application.Customer.Commands.SupplyRequest;
using Barandaz.Domian.Framework;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Barandaz.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplyRequestController : ControllerBase
    {
        private IMediator _mediator;
        public SupplyRequestController(IMediator mediator)
        {
            _mediator = mediator;   
        }

        [HttpPost]
        public async Task<IActionResult> SupplyRequest([FromBody] SupplyRequestCommand command , CancellationToken ct)
        {
            Result result = await _mediator.Send(command, ct);
            return result.IsSuccess ? Ok(result) : BadRequest(result.Error);
        }
    }
}
