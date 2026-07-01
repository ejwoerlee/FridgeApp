using FridgeApp.Models;
using FridgeApp.Services;
using Microsoft.Maui.Controls;

namespace FridgeApp.ViewModels;

public class ProductTypesViewModel : ViewModelBase
{
    private readonly IFridgeRepository _repository;

    private IReadOnlyList<ProductType> _productTypes = Array.Empty<ProductType>();
    private ProductType? _selectedProductType;

    public ProductTypesViewModel(IFridgeRepository repository)
    {
        _repository = repository;
        LoadCommand = new Command(async () => await LoadAsync());
        SaveCommand = new Command(async () => await SaveAsync());
        DeleteCommand = new Command(async () => await DeleteAsync());
        NewCommand = new Command(NewProductType);
    }

    public IReadOnlyList<ProductType> ProductTypes
    {
        get => _productTypes;
        set => SetProperty(ref _productTypes, value);
    }

    public ProductType? SelectedProductType
    {
        get => _selectedProductType;
        set => SetProperty(ref _selectedProductType, value);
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

            if (SelectedProductType is null && ProductTypes.Count > 0)
            {
                SelectedProductType = ProductTypes[0];
            }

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
        if (SelectedProductType is null)
        {
            StatusMessage = "Selecteer of maak een productsoort.";
            return;
        }

        if (string.IsNullOrWhiteSpace(SelectedProductType.Name))
        {
            StatusMessage = "Naam is verplicht.";
            return;
        }

        try
        {
            IsBusy = true;
            var selectedProductType = SelectedProductType;
            await _repository.SaveProductTypeAsync(SelectedProductType);
            await LoadCoreAsync();
            SelectedProductType = ProductTypes.FirstOrDefault(x => x.Id == selectedProductType?.Id);
            StatusMessage = "Productsoort opgeslagen.";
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
        if (SelectedProductType is null || SelectedProductType.Id == 0)
        {
            StatusMessage = "Selecteer een productsoort om te verwijderen.";
            return;
        }

        try
        {
            IsBusy = true;
            var selectedProductTypeId = SelectedProductType.Id;
            await _repository.DeleteProductTypeAsync(SelectedProductType.Id);
            await LoadCoreAsync();
            SelectedProductType = ProductTypes.FirstOrDefault(x => x.Id == selectedProductTypeId);
            NewProductType();
            StatusMessage = "Productsoort verwijderd.";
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

    private void NewProductType()
    {
        SelectedProductType = new ProductType();
        StatusMessage = string.Empty;
    }
}
