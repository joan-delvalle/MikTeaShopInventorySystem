using MikTeaShopInventorySystem.Models;
using MikTeaShopInventorySystem.Data;
using Microsoft.Maui.Controls;
using Microsoft.Extensions.DependencyInjection;

namespace MikTeaShopInventorySystem.Views
{
    public partial class EditProductPage : ContentPage
    {
        private readonly ProductDatabase _database;
        private readonly Product _product;

        public EditProductPage(Product product)
        {
            InitializeComponent();

            _database = App.Services.GetService<ProductDatabase>();
            _product = product;

            ProductNameEntry.Text = _product.Name;
            CategoryEntry.Text = _product.Category;
            QuantityEntry.Text = _product.Quantity.ToString();
            PriceEntry.Text = _product.Price.ToString("0.00");
        }

        private async void OnUpdateClicked(object sender, EventArgs e)
        {
            _product.Name = ProductNameEntry.Text;
            _product.Category = CategoryEntry.Text;

            bool quantityParsed = int.TryParse(QuantityEntry.Text, out int quantity);
            bool priceParsed = decimal.TryParse(PriceEntry.Text, out decimal price);

            if (string.IsNullOrWhiteSpace(_product.Name) || string.IsNullOrWhiteSpace(_product.Category) || !quantityParsed || !priceParsed)
            {
                await DisplayAlert("Error", "Please enter valid data.", "OK");
                return;
            }

            _product.Quantity = quantity;
            _product.Price = price;

            await _database.SaveProductAsync(_product);
            await DisplayAlert("Success", "Product updated!", "OK");
            await Shell.Current.GoToAsync("..");
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Confirm Delete", "Are you sure you want to delete this product?", "Yes", "No");
            if (confirm)
            {
                await _database.DeleteProductAsync(_product);
                await DisplayAlert("Deleted", "Product removed.", "OK");
                await Shell.Current.GoToAsync("..");
            }
        }
    }
}
