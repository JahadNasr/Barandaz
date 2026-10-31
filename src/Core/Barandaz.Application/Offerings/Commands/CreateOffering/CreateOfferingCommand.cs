using Barandaz.Application.Framework.Commands;
using Barandaz.Domian.Common;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Offering;
using Barandaz.Domian.Product;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Offerings.Commands.CreateOffering
{
    public record CreateOfferingCommand(
      string UserId,
      string ProductTypeName,
    string ProductId,
      decimal BasePrice,
      decimal totalWeight,
      decimal MinOrderQuantity,
      SupplyChannel Channel,
   int QualityStandardId,
   string QualityGradeName,
   string DeliveryProvince,
   string DeliveryCity,
   string DeliveryAddress,
   int deliveryTimeInDays,
   int PackageTypeId

  ) : IRequest<Result<long>>; // returns new Offering Id
}
