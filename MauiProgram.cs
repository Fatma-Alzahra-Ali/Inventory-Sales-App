using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using SalesOrdersApp.Infrastructure.Data;
using SalesOrdersApp.Infrastructure.Repositories;
using SalesOrdersApp.Infrastructure.Services;
using SalesOrdersApp.Pages;
using SalesOrdersApp.Shared;
using SalesOrdersApp.ViewModels;

namespace SalesOrdersApp;
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>().ConfigureFonts(static fonts =>
        {
            fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
        }).UseMauiCommunityToolkit();
#if DEBUG
        builder.Logging.AddDebug();
#endif
        builder.Services.AddSingleton<AppDbContext>();
        builder.Services.AddSingleton<IItemRepository, ItemRepository>();
        builder.Services.AddSingleton<ItemsViewModel>();
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<Items>();
        builder.Services.AddSingleton<CsvImportService>();
        builder.Services.AddTransient<SettingsPage>();
        
        return builder.Build();
    }
}