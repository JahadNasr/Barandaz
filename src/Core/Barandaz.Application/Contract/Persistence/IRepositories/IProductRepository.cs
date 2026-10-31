using Barandaz.Application.DTO.Product;
using Barandaz.Domian.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Contract.Persistence.IRepositories
{
    public interface IProductRepository : IRepository<Domian.Product.Product , ProductId>
    {
        Task<List<ProductDto>> GetAll();
    }
}
