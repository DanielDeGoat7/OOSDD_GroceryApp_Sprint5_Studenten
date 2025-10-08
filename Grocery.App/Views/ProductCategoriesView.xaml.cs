using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Grocery.App.ViewModels;

namespace Grocery.App.Views
{
    public partial class ProductCategoriesView : ContentPage, IQueryAttributable
    {
        private readonly ProductCategoriesViewModel _viewModel;
        public ProductCategoriesView(ProductCategoriesViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
            _viewModel = viewModel;
        }

        public async void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            int categoryId = 0;

            if (query.TryGetValue("CategoryId", out var categoryIdObj) && categoryIdObj is int id)
            {
                categoryId = id;
            }
            else if (query.TryGetValue("CategoryId", out var categoryIdStr) && int.TryParse(categoryIdStr?.ToString(), out int id2))
            {
                categoryId = id2;
            }

            if (categoryId != 0)
            {
                await _viewModel.LoadProductCategoriesByCategoryIdAsync(categoryId);
            }
        }
    }
}
