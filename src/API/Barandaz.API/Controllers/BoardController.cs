using Barandaz.Application.Board.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Barandaz.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class BoardController : ControllerBase
    {
        private readonly IMediator _mediator;
        public BoardController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Board(CancellationToken ct)
        {
            var res = await _mediator.Send(new GetBoardsOfferingsQuery(), ct);
            return Ok(res);
        }
    }
}
