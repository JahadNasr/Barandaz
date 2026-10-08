using Barandaz.Domian.Category.Events;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Category
{
    public class Category : AggregateRoot<CategoryId>
    {
        public string Name { get; private set; }
        public string? Description { get; private set; }
        public CategoryId? ParentId { get; private set; }  // برای چند سطحی
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private readonly List<Category> _children = new();
        public IReadOnlyCollection<Category> Children => _children.AsReadOnly();

        // navigation
        public Category? Parent { get; set; }

        private Category() { }

        private Category(CategoryId id, string name, string? description = null, CategoryId? parentId = null)
        {
            Id = id;
            Name = name;
            Description = description;
            ParentId = parentId;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }

        public static Result<Category> Create(
            CategoryId id,
            string name,
            string? description = null,
            CategoryId? parentId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Result.Failure<Category>(CategoryErrors.CategoryNameNullError());

            var category = new Category(id, name, description, parentId);
            category.AddDomainEvent(new CategoryCreatedEvent(id.Value, name));
            return Result<Category>.Success(category);
        }

        public Result Update(string name, string? description)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Result.Failure(CategoryErrors.CategoryNameNullError());

            Name = name;
            Description = description;
            AddDomainEvent(new CategoryUpdatedEvent(Id.Value, name));
            return Result.Success();
        }

        public Result ToggleActiveStatus(bool status)
        {
            IsActive = status;
            AddDomainEvent(new CategoryStatusChangedEvent(Id.Value, status));
            return Result.Success();
        }
    }
}
