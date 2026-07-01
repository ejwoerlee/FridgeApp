using FridgeApp.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace FridgeApp.Views;

public partial class MovementPage : ContentPage
{
    public MovementPage()
    {
        InitializeComponent();
        BindingContext = App.Services.GetRequiredService<MovementViewModel>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is MovementViewModel vm)
        {
            await vm.LoadAsync();
        }
    }
}
