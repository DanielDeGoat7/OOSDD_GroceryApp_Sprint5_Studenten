using CommunityToolkit.Mvvm.ComponentModel;

namespace Grocery.Core.Models
{
    public partial class Product : Model
    {
        [ObservableProperty]
        public int stock;
        public int Price { get; set; }
        public DateOnly ShelfLife { get; set; }
        public Product(int id, string name, int stock, int price) : this(id, name, stock, price, default) { }

        public Product(int id, string name, int stock, int price, DateOnly shelfLife) : base(id, name) 
        {
            Stock = stock;
            Price = price;
            ShelfLife = shelfLife;
        }
        public override string? ToString()
        {
            return $"{Name} - {Stock} op voorraad - ${Price}";
        }
    }
}
