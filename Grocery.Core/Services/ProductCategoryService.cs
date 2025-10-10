using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Grocery.Core.Interfaces.Repositories;
using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;

namespace Grocery.Core.Services
{
    public class ProductCategoryService : IProductCategoryService
    {
        private readonly IProductCategoryRepository _productCategoryRepository;

        public ProductCategoryService(IProductCategoryRepository productCategoryRepository)
        {
            _productCategoryRepository = productCategoryRepository;
        }

        public Task<IEnumerable<ProductCategory>> GetAllAsync()
        {
            return _productCategoryRepository.GetAllAsync();
        }

        public Task<ProductCategory?> GetByIdAsync(int id)
        {
            return _productCategoryRepository.GetByIdAsync(id);
        }

        public Task AddAsync(ProductCategory productCategory)
        {
            return _productCategoryRepository.AddAsync(productCategory);
        }

        public Task UpdateAsync(ProductCategory productCategory)
        {
            return _productCategoryRepository.UpdateAsync(productCategory);
        }

        public Task DeleteAsync(int id)
        {
            return _productCategoryRepository.DeleteAsync(id);
        }

        public Task<IEnumerable<ProductCategory>> GetByCategoryIdAsync(int categoryId)
        {
            return _productCategoryRepository.GetByCategoryIdAsync(categoryId);
        }

        public Task<IEnumerable<ProductCategory>> GetByProductIdAsync(int productId)
        {
            return _productCategoryRepository.GetByProductIdAsync(productId);
        }
    }
}
