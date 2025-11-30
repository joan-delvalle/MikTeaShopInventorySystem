using MikTeaShopInventorySystem.Views;

namespace MikTeaShopInventorySystem
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(AddProductPage), typeof(AddProductPage));
            Routing.RegisterRoute(nameof(EditProductPage), typeof(EditProductPage));
            Routing.RegisterRoute(nameof(InventoryPage), typeof(InventoryPage));
        }
    }
}
