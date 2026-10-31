using Barandaz.Application.DTO.Product;
using Barandaz.Application.Product.Queries.GetProducts;
using Barandaz.Domian.Framework;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Barandaz.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ProductsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            Result<List<ProductDto>> res = await _mediator.Send(new GetProductsQuery());

            return res.IsSuccess ? Ok(res.Value) : BadRequest(res.Error);
        }
    }
}
