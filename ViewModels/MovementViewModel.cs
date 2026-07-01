using System.ComponentModel;
using FridgeApp.Models;
using FridgeApp.Services;
using Microsoft.Maui.Controls;

namespace FridgeApp.ViewModels;

public class MovementViewModel : ViewModelBase
{
    private readonly IFridgeRepository _repository;

    private IReadOnlyList<Product> _products = Array.Empty<Product>();
    private Product? _selectedProduct;
    private int _amount = 1;
    private DateTime _movementDate = DateTime.Today;

    public MovementViewModel(IFridgeRepository repository)
    {
        _repository = repository;
        LoadCommand = new Command(async () => await LoadAsync());
        AddCommand = new Command(async () => await ApplyMovementAsync(MovementDirection.Added));
        RetrieveCommand = new Command(async () => await ApplyMovementAsync(MovementDirection.Retrieved));
        NewMovementCommand = new Command(() =>
        {
            Amount = 1;
            MovementDate = DateTime.Today;
            StatusMessage = string.Empty;
        });
    }

    public IReadOnlyList<Product> Products
    {
        get => _products;
        set => SetProperty(ref _products, value);
    }

    public Product? SelectedProduct
    {
        get => _selectedProduct;
        set
        {
            if (SetProperty(ref _selectedProduct, value))
            {
                OnSelectedProductChanged();
            }
        }
    }

    public int Amount
    {
        get => _amount;
        set => SetProperty(ref _amount, value);
    }

    public DateTime MovementDate
    {
        get => _movementDate;
        set => SetProperty(ref _movementDate, value);
    }

    public string CurrentStockText => SelectedProduct is null ? "0" : SelectedProduct.StockAmount.ToString();

    public Command LoadCommand { get; }

    public Command AddCommand { get; }

    public Command RetrieveCommand { get; }

    public Command NewMovementCommand { get; }

    public async Task LoadAsync()
    {
        if (IsBusy)
        {
            return;
        }

        await LoadCoreAsync();
    }

    private async Task LoadCoreAsync()
    {
        try
        {
            IsBusy = true;
            Products = await _repository.GetProductsAsync();
            SelectedProduct ??= Products.FirstOrDefault();
            StatusMessage = string.Empty;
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

    private async Task ApplyMovementAsync(MovementDirection direction)
    {
        if (SelectedProduct is null)
        {
            StatusMessage = "Selecteer een product.";
            return;
        }

        try
        {
            IsBusy = true;
            var selectedProductId = SelectedProduct.Id;
            await _repository.MoveProductAsync(SelectedProduct.Id, Amount, direction, MovementDate);
            await LoadCoreAsync();
            SelectedProduct = Products.FirstOrDefault(x => x.Id == selectedProductId) ?? Products.FirstOrDefault();
            StatusMessage = direction == MovementDirection.Added
                ? "Product toegevoegd aan de koelkast."
                : "Product uit de koelkast gehaald.";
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

    private void OnSelectedProductChanged()
    {
        OnPropertyChanged(nameof(CurrentStockText));
        Amount = Math.Max(1, Amount);
    }
 }
