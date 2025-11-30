using Microsoft.Maui.Controls;
using System;

namespace MikTeaShopInventorySystem.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string username = UsernameEntry.Text;
            string password = PasswordEntry.Text;

            if (username == "jai" && password == "123456789")
            {
                await Shell.Current.GoToAsync("//HomePage");
            }
            else
            {
                await DisplayAlert("Login Failed", "Invalid username or password", "OK");
            }
        }
    }
}
