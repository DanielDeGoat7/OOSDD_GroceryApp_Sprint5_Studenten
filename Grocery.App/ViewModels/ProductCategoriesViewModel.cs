using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Grocery.App.ViewModels
{
    public class ProductCategoriesViewModel
    {
        private readonly IProductCategoryService _productCategoryService;

        public ObservableCollection<ProductCategory> ProductCategories { get; } = new();

        public ProductCategoriesViewModel(IProductCategoryService productCategoryService)
        {
            _productCategoryService = productCategoryService;
        }

        public async Task LoadProductCategoriesByCategoryIdAsync(int categoryId)
        {
            var productCategories = await _productCategoryService.GetByCategoryIdAsync(categoryId);
            ProductCategories.Clear();
            foreach (var pc in productCategories)
            {
                ProductCategories.Add(pc);
            }
        }
    }
}
