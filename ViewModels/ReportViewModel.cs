using FridgeApp.Models;
using FridgeApp.Services;
using Microsoft.Maui.Controls;

namespace FridgeApp.ViewModels;

public class ReportViewModel : ViewModelBase
{
    private readonly IFridgeRepository _repository;

    private IReadOnlyList<Product> _products = Array.Empty<Product>();
    private IReadOnlyList<DateTime> _availableDates = Array.Empty<DateTime>();
    private IReadOnlyList<InventoryOverviewItem> _overview = Array.Empty<InventoryOverviewItem>();
    private Product? _selectedProduct;
    private DateTime _selectedDate = DateTime.Today;

    public ReportViewModel(IFridgeRepository repository)
    {
        _repository = repository;
        LoadCommand = new Command(async () => await LoadAsync());
        RefreshCommand = new Command(async () => await RefreshAsync());
    }

    public IReadOnlyList<Product> Products
    {
        get => _products;
        set => SetProperty(ref _products, value);
    }

    public IReadOnlyList<DateTime> AvailableDates
    {
        get => _availableDates;
        set => SetProperty(ref _availableDates, value);
    }

    public IReadOnlyList<InventoryOverviewItem> Overview
    {
        get => _overview;
        set => SetProperty(ref _overview, value);
    }

    public Product? SelectedProduct
    {
        get => _selectedProduct;
        set => SetProperty(ref _selectedProduct, value);
    }

    public DateTime SelectedDate
    {
        get => _selectedDate;
        set => SetProperty(ref _selectedDate, value);
    }

    public Command LoadCommand { get; }

    public Command RefreshCommand { get; }

    public async Task LoadAsync()
    {
        if (IsBusy)
        {
            return;
        }

        try
        {
            IsBusy = true;
            Products = await _repository.GetProductsAsync();
            AvailableDates = await _repository.GetAvailableMovementDatesAsync();

            SelectedProduct ??= Products.FirstOrDefault();
            SelectedDate = AvailableDates.FirstOrDefault() == default
                ? DateTime.Today
                : AvailableDates.FirstOrDefault();

            await RefreshAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task RefreshAsync()
    {
        try
        {
            IsBusy = true;
            Overview = await _repository.GetInventoryOverviewAsync(SelectedProduct?.Id, SelectedDate);
            StatusMessage = Overview.Count == 0
                ? "Geen voorraad gevonden voor de gekozen filters."
                : string.Empty;
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
