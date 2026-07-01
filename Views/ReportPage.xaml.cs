using FridgeApp.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace FridgeApp.Views;

public partial class ReportPage : ContentPage
{
    public ReportPage()
    {
        InitializeComponent();
        BindingContext = App.Services.GetRequiredService<ReportViewModel>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is ReportViewModel vm)
        {
            await vm.LoadAsync();
        }
    }
}
