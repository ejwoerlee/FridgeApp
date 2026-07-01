using FridgeApp.Data;
using FridgeApp.Services;
using FridgeApp.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Storage;

namespace FridgeApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts => { });

        builder.Services.AddDbContextFactory<FridgeDbContext>(options =>
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "fridgeapp.db");
            options.UseSqlite($"Data Source={dbPath}");
        });

        builder.Services.AddSingleton<IDatabaseInitializer, DatabaseInitializer>();
        builder.Services.AddSingleton<IFridgeRepository, FridgeRepository>();
        builder.Services.AddSingleton<INavigationService, ShellNavigationService>();

        builder.Services.AddTransient<HomeViewModel>();
        builder.Services.AddTransient<MovementViewModel>();
        builder.Services.AddTransient<ProductsViewModel>();
        builder.Services.AddTransient<ReportViewModel>();
        builder.Services.AddTransient<ProductTypesViewModel>();

        return builder.Build();
    }
}
