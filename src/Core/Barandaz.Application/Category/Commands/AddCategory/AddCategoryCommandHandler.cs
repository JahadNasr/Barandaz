using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Domian.Category;
using Barandaz.Domian.Framework;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Category.Commands.AddCategory
{
    public class AddCategoryCommandHandler : IRequestHandler<AddCategoryCommand, Result<long>>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IIdGenerator<long> _idGenerator;
        public AddCategoryCommandHandler(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork , IIdGenerator<long> idGenerator)
        {
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
            _idGenerator = idGenerator;
        }

        public async Task<Result<long>> Handle(AddCategoryCommand request, CancellationToken cancellationToken)
        {
            if (request is null)
                return Result.Failure<long>(CategoryErrors.RequestNullError());
            if (await _categoryRepository.ExistWithName_ParentId(request.Name, request.ParentId))
                return Result.Failure<long>(CategoryErrors.NameExistOnParentCategoryError());

            Result<Domian.Category.Category> result = Domian.Category.Category.Create(
                CategoryId.From(_idGenerator.GetId()),
                request.Name,
                request.Description,
                request.ParentId is null ? null : CategoryId.From(request.ParentId.Value)
            );

            if (!result.IsSuccess)
                return Result.Failure<long>(result.Error);

            await _categoryRepository.AddAsync(result.Value , cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success<long>(result.Value.Id.Value);
        }
    }
}
