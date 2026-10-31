using Barandaz.Application.DTO.Product;
using Barandaz.Domian.Framework;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Product.Queries.GetProducts
{
    public class GetProductsQuery : IRequest<Result<List<ProductDto>>>
    {
    }
}
