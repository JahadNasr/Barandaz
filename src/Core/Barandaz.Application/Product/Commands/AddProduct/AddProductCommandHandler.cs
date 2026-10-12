using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Domian.Category;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Product;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Product.Commands.AddProduct
{
    public class AddProductCommandHandler : IRequestHandler<AddProductCommand, Result<long>>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IIdGenerator<long> _idGenerator;

        public AddProductCommandHandler
            (ICategoryRepository categoryRepository , IIdGenerator<long> idGenerator 
            , IProductRepository productRepository , IUnitOfWork unitOfWork)
        {
            _categoryRepository = categoryRepository;
            _idGenerator = idGenerator;
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<long>> Handle(AddProductCommand request, CancellationToken cancellationToken)
        {
            Domian.Category.Category? category = await _categoryRepository.GetByIdAsync(CategoryId.From(request.CategoryId));
            if (category is null)
                return Result.Failure<long>(ProductErrors.CategoryNotFoundError());

            Domian.Product.Product product = new Domian.Product.Product(
                    ProductId.From(_idGenerator.GetId()),
                    request.CategoryId , 
                    request.Name , 
                    request.Description , 
                    request.ImageUrl , 
                    request.ProductUnitOfMeasure , 
                    request.FeePercentage , 
                    request.PenaltyPercentage
                );

            await _productRepository.AddAsync( product );
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success<long>(product.Id.Value);
        }
    }
}
