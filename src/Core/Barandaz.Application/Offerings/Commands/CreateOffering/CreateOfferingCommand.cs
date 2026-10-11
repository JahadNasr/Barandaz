using Barandaz.Application.Framework.Commands;
using Barandaz.Domian.Common;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Offering;
using Barandaz.Domian.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Offerings.Commands.CreateOffering
{
    public record CreateOfferingCommand(
      long BrokerId,
      long supplierId ,
      string ProductTypeName,
    long ProductId,
      decimal BasePrice,
      decimal totalWeight,
      decimal MinOrderQuantity,
      SupplyChannel Channel,
      DateTime expiryDate ,
   int QualityStandardId ,
   string QualityGradeName ,
   int deliveryTimeInDays,
   string description ,
   int PackageTypeId

  ) : ICommand<long>; // returns new Offering Id
}
