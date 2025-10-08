using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Grocery.Core.Interfaces.Repositories;
using Grocery.Core.Models;

namespace Grocery.Core.Data.Repositories
{
    public class ProductCategoryRepository : IProductCategoryRepository
    {
        private readonly List<ProductCategory> _productCategories = new();

        public Task<IEnumerable<ProductCategory>> GetAllAsync()
        {
            return Task.FromResult(_productCategories.AsEnumerable());
        }


        public Task AddAsync(ProductCategory productCategory)
        {
            productCategory.Id = _productCategories.Count > 0 ? _productCategories.Max(x => x.Id) + 1 : 1;
            _productCategories.Add(productCategory);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            var pc = _productCategories.FirstOrDefault(x => x.Id == id);
            if (pc != null)
            {
                _productCategories.Remove(pc);
            }
            return Task.CompletedTask;
        }

        public Task<ProductCategory?> GetByIdAsync(int id)
        {
            var pc = _productCategories.FirstOrDefault(x => x.Id == id);
            return Task.FromResult(pc);
        }

        public Task UpdateAsync(ProductCategory productCategory)
        {
            var existing = _productCategories.FirstOrDefault(x => x.Id == productCategory.Id);
            if (existing != null)
            {
                existing.Name = productCategory.Name;
                existing.ProductId = productCategory.ProductId;
                existing.CategoryId = productCategory.CategoryId;
            }
            return Task.CompletedTask;
        }

        public Task<IEnumerable<ProductCategory>> GetByCategoryIdAsync(int categoryId)
        {
            var result = _productCategories.Where(x => x.CategoryId == categoryId);
            return Task.FromResult(result.AsEnumerable());
        }

        public Task<IEnumerable<ProductCategory>> GetByProductIdAsync(int productId)
        {
            var result = _productCategories.Where(x => x.ProductId == productId);
            return Task.FromResult(result.AsEnumerable());
        }
    }
}
