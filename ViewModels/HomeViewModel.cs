using FridgeApp.Services;
using FridgeApp.Views;
using Microsoft.Maui.Controls;

namespace FridgeApp.ViewModels;

public class HomeViewModel : ViewModelBase
{
    private readonly INavigationService _navigationService;

    public HomeViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService;
        OpenMovementCommand = new Command(async () => await _navigationService.GoToAsync(nameof(MovementPage)));
        OpenProductsCommand = new Command(async () => await _navigationService.GoToAsync(nameof(ProductsPage)));
        OpenReportCommand = new Command(async () => await _navigationService.GoToAsync(nameof(ReportPage)));
        OpenMaintenanceCommand = new Command(async () => await _navigationService.GoToAsync(nameof(ProductTypesPage)));
    }

    public Command OpenMovementCommand { get; }

    public Command OpenProductsCommand { get; }

    public Command OpenReportCommand { get; }

    public Command OpenMaintenanceCommand { get; }
}
