using FridgeApp.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace FridgeApp.Views;

public partial class ProductsPage : ContentPage
{
    public ProductsPage()
    {
        InitializeComponent();
        BindingContext = App.Services.GetRequiredService<ProductsViewModel>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is ProductsViewModel vm)
        {
            await vm.LoadAsync();
        }
    }
}
