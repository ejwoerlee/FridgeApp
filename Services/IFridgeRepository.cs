using FridgeApp.Models;

namespace FridgeApp.Services;

public interface IFridgeRepository
{
    Task<IReadOnlyList<ProductType>> GetProductTypesAsync();

    Task<ProductType?> GetProductTypeByIdAsync(int id);

    Task SaveProductTypeAsync(ProductType productType);

    Task DeleteProductTypeAsync(int id);

    Task<IReadOnlyList<Product>> GetProductsAsync();

    Task<Product?> GetProductByIdAsync(int id);

    Task SaveProductAsync(Product product);

    Task DeleteProductAsync(int id);

    Task MoveProductAsync(int productId, int amount, MovementDirection direction, DateTime movementDate);

    Task<IReadOnlyList<InventoryOverviewItem>> GetInventoryOverviewAsync(int? productId, DateTime? asOfDate);

    Task<IReadOnlyList<DateTime>> GetAvailableMovementDatesAsync();
}
