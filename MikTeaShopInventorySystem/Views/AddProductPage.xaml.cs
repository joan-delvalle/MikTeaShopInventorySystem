using Microsoft.Maui.Controls;
using Microsoft.Extensions.DependencyInjection;
using MikTeaShopInventorySystem.Data;
using MikTeaShopInventorySystem.Models;

namespace MikTeaShopInventorySystem.Views
{
    public partial class AddProductPage : ContentPage
    {
        private readonly ProductDatabase _database;

        private Image ProductImage => this.FindByName<Image>("ProductImage");

        public AddProductPage()
        {
            InitializeComponent();
            _database = App.Services.GetService<ProductDatabase>();
        }


        private void OnProductSelected(object sender, EventArgs e)
        {
            string selected = ProductPicker.SelectedItem?.ToString();
            if (selected == null) return;

            string imageFile = selected.ToLower() switch
            {
                "RedVelvet" => "rdvlvt.jpeg",
                "WinterMelon" => "wntrmln.jpeg",
                "Okinawa" => "oknw.jpeg",
                "Strawberry" => "strwbrry.jpeg",
                "Matcha" => "mtch.jpeg",
                "Ube" => "ube.jpeg",
                _=> null
            };

            if (imageFile != null)
                ProductImage.Source = ImageSource.FromFile(imageFile);
        }

        private async void OnAddProductClicked(object sender, EventArgs e)
        {
            string name = ProductPicker.SelectedItem?.ToString();
            string category = CategoryPicker.SelectedItem?.ToString();
            bool priceValid = decimal.TryParse(PriceEntry.Text, out decimal price);
            bool quantityValid = int.TryParse(QuantityEntry.Text, out int quantity);

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(category) || !priceValid || !quantityValid)
            {
                await this.DisplayAlert("Error", "Please fill all fields correctly.", "OK");
                return;
            }

            var product = new Product
            {
                Name = name,
                Category = category,
                Price = price,
                Quantity = quantity
            };

            await _database.SaveProductAsync(product);
            await this.DisplayAlert("Success", "Product added!", "OK");
            await Shell.Current.GoToAsync("..");
        }

        private async Task DisplayAlert(string v1, string v2, string v3)
        {
         
        }
    }
}
