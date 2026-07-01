using FridgeApp.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace FridgeApp.Views;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
        BindingContext = App.Services.GetRequiredService<HomeViewModel>();
    }
}
