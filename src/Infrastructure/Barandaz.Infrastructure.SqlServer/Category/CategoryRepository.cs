using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Domian.Category;
using Barandaz.Domian.Framework;
using Barandaz.Infrastructure.SqlServer.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.SqlServer.Category
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly BarandazDbContext _context;
        public CategoryRepository(BarandazDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Domian.Category.Category entity, CancellationToken ct = default) 
            => await _context.AddAsync(entity, ct);

        public async Task<bool> ExistWithName_ParentId(string name, long? parentId)
        {
            if (parentId is null || parentId <= 0)
            {
                return await _context.Categories.AnyAsync(
                    x => x.Name == name && x.ParentId == null
                );
            }

            var parentCategoryId = CategoryId.From(parentId.Value);
            return await _context.Categories.AnyAsync(
                x => x.Name == name && x.ParentId == parentCategoryId
            );
        }

        public async Task<Domian.Category.Category?> GetByIdAsync(CategoryId id, CancellationToken ct = default)
            => await _context.Categories.SingleOrDefaultAsync(x => x.Id == id, ct);
        public void Remove(Domian.Category.Category entity) 
            => _context.Categories.Remove(entity);

        public void Update(Domian.Category.Category entity)
            => _context.Categories.Update(entity);
    }
}
