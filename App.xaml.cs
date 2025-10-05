using Microsoft.Maui.Controls;
using SalesOrdersApp.Pages;

namespace SalesOrdersApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

#pragma warning disable CS0618
        MainPage = new NavigationPage(new MainPage());
#pragma warning restore CS0618 
    }
}