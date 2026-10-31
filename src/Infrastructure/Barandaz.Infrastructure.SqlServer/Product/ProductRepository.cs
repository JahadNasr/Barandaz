using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.DTO.Product;
using Barandaz.Domian.Product;
using Barandaz.Infrastructure.SqlServer.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.SqlServer.Product
{
    public class ProductRepository : IProductRepository
    {
        private readonly BarandazDbContext _context;
        public ProductRepository(BarandazDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Domian.Product.Product entity, CancellationToken ct = default)
            => await _context.Products.AddAsync(entity, ct);

        public async Task<List<ProductDto>> GetAll() =>
            await _context.Products
                .AsNoTracking()
                .Select(x => new ProductDto
                {
                    ProductId = x.Id.Value.ToString(),
                    ProductName = x.Name
                }).ToListAsync();

        public async Task<Domian.Product.Product?> GetByIdAsync(ProductId id, CancellationToken ct = default)
            => await _context.Products.SingleOrDefaultAsync(x => x.Id.Value == id.Value , ct);

        public void Remove(Domian.Product.Product entity)
            => _context.Products.Remove(entity);

        public void Update(Domian.Product.Product entity)
            => _context.Products.Update(entity);
    }
}
