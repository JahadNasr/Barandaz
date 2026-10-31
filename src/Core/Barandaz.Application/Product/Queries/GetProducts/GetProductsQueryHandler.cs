using Barandaz.Application.Contract.Persistence.IRepositories;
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
    public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, Result<List<ProductDto>>>
    {
        private readonly IProductRepository _productRepository;
        public GetProductsQueryHandler(IProductRepository product)
        {
            _productRepository = product;
        }
        public async Task<Result<List<ProductDto>>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {
            return Result.Success(await _productRepository.GetAll());
        }
    }
}
