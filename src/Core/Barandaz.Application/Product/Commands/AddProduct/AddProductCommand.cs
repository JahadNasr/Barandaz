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
    public class AddProductCommand : IRequest<Result<long>>
    {
        public long CategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public ProductUnitOfMeasure ProductUnitOfMeasure { get; set; }
        public decimal FeePercentage { get; set; }
        public decimal PenaltyPercentage { get; set; }
    }
}
