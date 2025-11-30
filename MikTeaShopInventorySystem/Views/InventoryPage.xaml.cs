using MikTeaShopInventorySystem.Data;
using MikTeaShopInventorySystem.Models;
using Microsoft.Maui.Controls;
using Microsoft.Extensions.DependencyInjection;

namespace MikTeaShopInventorySystem.Views
{
    public partial class InventoryPage : ContentPage
    {
        private readonly ProductDatabase _database;
        private List<Product> _allProducts = new List<Product>();


        public InventoryPage()
        {
            InitializeComponent();
            _database = App.Services.GetService<ProductDatabase>();



        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            _allProducts = await _database.GetProductsAsync();
            AddCategoryImages(_allProducts);

            var categories = _allProducts
                .Select(p => p.Category)
                .Distinct()
                .ToList();

            CategoryPicker.ItemsSource = categories;
            ProductsCollection.ItemsSource = _allProducts;
            UpdateTotalQuantity(_allProducts);
        }

        private void AddCategoryImages(List<Product> products)
        {
            foreach (var product in products)
            {
                product.CategoryImage = product.Category switch
                {
                    "Panasonic" => "panasonic.png",
                    "LG" => "lg.png",
                    "Hisense" => "hisense.jpeg",
                    _ => "defaultlpg.png"
                };
            }
        }

        private void OnCategoryChanged(object sender, EventArgs e)
        {
            string selectedCategory = CategoryPicker.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(selectedCategory))
            {
                var filtered = _allProducts.Where(p => p.Category == selectedCategory).ToList();
                ProductsCollection.ItemsSource = filtered;
                UpdateTotalQuantity(filtered);
            }
            else
            {
                ProductsCollection.ItemsSource = _allProducts;
                UpdateTotalQuantity(_allProducts);
            }
        }

        private void UpdateTotalQuantity(List<Product> products)
        {
            int totalQty = products.Sum(p => p.Quantity);
            TotalQuantityLabel.Text = $"Total Quantity: {totalQty}";
        }

        private async void OnAddProductClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(AddProductPage));

        }

        private async void OnEditClicked(object sender, EventArgs e)
        {
            if ((sender as Button)?.CommandParameter is Product selectedProduct)
            {
                await Navigation.PushAsync(new EditProductPage(selectedProduct));

            }
        }

        private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ProductsCollection.SelectedItem = null;
        }

        private async void OnExportClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Feature Disabled", "CSV export has been removed.", "OK");
        }
    }
}
