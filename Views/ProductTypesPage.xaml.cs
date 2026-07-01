using FridgeApp.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace FridgeApp.Views;

public partial class ProductTypesPage : ContentPage
{
    public ProductTypesPage()
    {
        InitializeComponent();
        BindingContext = App.Services.GetRequiredService<ProductTypesViewModel>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is ProductTypesViewModel vm)
        {
            await vm.LoadAsync();
        }
    }
}
