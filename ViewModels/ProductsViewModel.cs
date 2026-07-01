using FridgeApp.Models;
using FridgeApp.Services;
using Microsoft.Maui.Controls;

namespace FridgeApp.ViewModels;

public class ProductsViewModel : ViewModelBase
{
    private readonly IFridgeRepository _repository;

    private IReadOnlyList<Product> _products = Array.Empty<Product>();
    private IReadOnlyList<ProductType> _productTypes = Array.Empty<ProductType>();
    private Product? _selectedProduct;
    private ProductType? _selectedProductType;

    public ProductsViewModel(IFridgeRepository repository)
    {
        _repository = repository;
        LoadCommand = new Command(async () => await LoadAsync());
        SaveCommand = new Command(async () => await SaveAsync());
        DeleteCommand = new Command(async () => await DeleteAsync());
        NewCommand = new Command(NewProduct);
    }

    public IReadOnlyList<Product> Products
    {
        get => _products;
        set => SetProperty(ref _products, value);
    }

    public IReadOnlyList<ProductType> ProductTypes
    {
        get => _productTypes;
        set => SetProperty(ref _productTypes, value);
    }

    public Product? SelectedProduct
    {
        get => _selectedProduct;
        set
        {
            if (SetProperty(ref _selectedProduct, value))
            {
                SyncSelectedProductType();
            }
        }
    }

    public ProductType? SelectedProductType
    {
        get => _selectedProductType;
        set
        {
            if (SetProperty(ref _selectedProductType, value) && SelectedProduct is not null)
            {
                SelectedProduct.ProductTypeId = value?.Id ?? 0;
            }
        }
    }

    public Command LoadCommand { get; }

    public Command SaveCommand { get; }

    public Command DeleteCommand { get; }

    public Command NewCommand { get; }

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
            ProductTypes = await _repository.GetProductTypesAsync();
            Products = await _repository.GetProductsAsync();

            if (SelectedProduct is null && Products.Count > 0)
            {
                SelectedProduct = Products[0];
            }

            SyncSelectedProductType();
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

    private async Task SaveAsync()
    {
        if (SelectedProduct is null)
        {
            StatusMessage = "Selecteer of maak een product.";
            return;
        }

        if (string.IsNullOrWhiteSpace(SelectedProduct.Name))
        {
            StatusMessage = "Productnaam is verplicht.";
            return;
        }

        try
        {
            IsBusy = true;
            var selectedProduct = SelectedProduct;
            await _repository.SaveProductAsync(SelectedProduct);
            await LoadCoreAsync();
            SelectedProduct = Products.FirstOrDefault(x => x.Id == selectedProduct?.Id);
            StatusMessage = "Product opgeslagen.";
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

    private async Task DeleteAsync()
    {
        if (SelectedProduct is null || SelectedProduct.Id == 0)
        {
            StatusMessage = "Selecteer een product om te verwijderen.";
            return;
        }

        try
        {
            IsBusy = true;
            var selectedProductId = SelectedProduct.Id;
            await _repository.DeleteProductAsync(SelectedProduct.Id);
            await LoadCoreAsync();
            SelectedProduct = Products.FirstOrDefault(x => x.Id == selectedProductId);
            NewProduct();
            StatusMessage = "Product verwijderd.";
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

    private void NewProduct()
    {
        SelectedProduct = new Product
        {
            StockAmount = 0,
            LastMovementDate = DateTime.Today,
            ProductTypeId = ProductTypes.FirstOrDefault()?.Id ?? 0
        };
        SyncSelectedProductType();
        StatusMessage = string.Empty;
    }

    private void SyncSelectedProductType()
    {
        if (SelectedProduct is null)
        {
            SelectedProductType = ProductTypes.FirstOrDefault();
            return;
        }

        SelectedProductType = ProductTypes.FirstOrDefault(x => x.Id == SelectedProduct.ProductTypeId)
            ?? ProductTypes.FirstOrDefault();
    }
}
