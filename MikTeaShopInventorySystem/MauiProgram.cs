using Microsoft.Extensions.Logging;
using MikTeaShopInventorySystem.Data;
using System.IO;

namespace MikTeaShopInventorySystem
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();


            // ✅ Register App and pass IServiceProvider
            builder.Services.AddSingleton<App>(sp =>
            {
                // App will receive the built service provider
                return new App(sp);
            });

            builder
                .UseMauiApp<App>() // still needed here
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            // ✅ Define DB path
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "products.db");

            // ✅ Register ProductDatabase with the dbPath
            builder.Services.AddSingleton(new ProductDatabase(dbPath));

            return builder.Build();
        }
    }
}
