using Barandaz.Application.Admin.Commands.ApproveCustomer;
using Barandaz.Application.Admin.Commands.RejectCustomer;
using Barandaz.Application.Category.Commands.AddCategory;
using Barandaz.Application.Product.Commands.AddProduct;
using Barandaz.Domian.Framework;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Barandaz.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AdminsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("approve")]
        public async Task<IActionResult> ApproveCustomer([FromBody] ApproveCustomerCommand command , CancellationToken ct)
        {
            Result res = await _mediator.Send(command , ct);

            return res.IsSuccess ? Ok() : BadRequest(res.Error);
        }

        [HttpPost("reject")]
        public async Task<IActionResult> RejectCustomer([FromBody] RejectCustomerCommand command , CancellationToken ct)
        {
            Result res = await _mediator.Send(command , ct);

            return res.IsSuccess ? Ok() : BadRequest(res.Error);
        }

        [HttpPost("product")]
        public async Task<IActionResult> AddProduct([FromBody] AddProductCommand command , CancellationToken ct)
        {
            Result<long> res = await _mediator.Send(command , ct);

            return res.IsSuccess ? Ok(res.Value) : BadRequest(res.Error);
        }

        [HttpPost("category")]
        public async Task<IActionResult> AddCategory([FromBody] AddCategoryCommand command , CancellationToken ct)
        {
            Result<long> res = await _mediator.Send(command , ct);

            return res.IsSuccess ? Ok(res.Value) : BadRequest(res.Error);
        }
    }
}
