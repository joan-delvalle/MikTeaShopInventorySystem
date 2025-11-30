using System;
using Microsoft.Maui.Controls;
using MikTeaShopInventorySystem.Views; // ✅ Required for nameof(InventoryPage), etc.

namespace MikTeaShopInventorySystem.Views
{
    public partial class HomePage 
    {
        public HomePage()
        {
            InitializeComponent();
        }

        private async void OnInventoryClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(InventoryPage)); // ✅ fixed route name
        }

        private async void OnAddProductClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(AddProductPage)); // ✅ fixed route name
        }
    }
}
