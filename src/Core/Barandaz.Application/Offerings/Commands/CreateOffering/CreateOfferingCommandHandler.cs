using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.Framework.Commands;
using Barandaz.Domian.Common;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Offering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Offerings.Commands.CreateOffering
{
    public class CreateOfferingCommandHandler : ICommandHandler<CreateOfferingCommand, long>
    {
        private readonly IOfferingRepository _repository;
        private readonly ICurrentUserService _currentUser;
        private readonly IDateTimeProvider _dateTime;
        private readonly IIdGenerator<long> _idGenerator;

        public CreateOfferingCommandHandler(
            IOfferingRepository repository,
            ICurrentUserService currentUser,
            IDateTimeProvider dateTime,
            IIdGenerator<long> idGenerator)
        {
            _repository = repository;
            _currentUser = currentUser;
            _dateTime = dateTime;
            _idGenerator = idGenerator;
        }

        public async Task<Result<long>> Handle(CreateOfferingCommand command, CancellationToken ct)
        {
            var id = _idGenerator.GetId();

            var qualityGrade = QualityGrade.Create(
    command.QualityStandardId,
    command.QualityGradeName
);
            var totalWeight = Weight.Create(command.totalWeight);
            var minimumOrderWeight = Weight.Create(command.MinOrderQuantity);
            var productType = ProductType.Create(command.ProductId, command.ProductTypeName);
          

            var basePrice = Money.Create(command.BasePrice);
            var offering = Offering.Create(
               id,
                supplierBrokerId: command.BrokerId,
                productType: productType,
                basePrice:basePrice,
               supplyChannel: command.Channel,
                supplierId: _currentUser.UserId,
               qualityGrade:qualityGrade,
               totalWeight:totalWeight,
               minimumOrderWeight: minimumOrderWeight,
               deliveryTimeInDays:command.deliveryTimeInDays,
               description:command.description,
               packagingTypeId:command.PackageTypeId
            );

         
           
            await _repository.AddAsync(offering, ct);
            return offering.Id;
        }
    }
}
