using FridgeApp.Data;
using FridgeApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FridgeApp.Services;

public class FridgeRepository : IFridgeRepository
{
    private readonly IDbContextFactory<FridgeDbContext> _contextFactory;
    private readonly IDatabaseInitializer _initializer;

    public FridgeRepository(IDbContextFactory<FridgeDbContext> contextFactory, IDatabaseInitializer initializer)
    {
        _contextFactory = contextFactory;
        _initializer = initializer;
    }

    public async Task<IReadOnlyList<ProductType>> GetProductTypesAsync()
    {
        await _initializer.InitializeAsync();
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.ProductTypes
            .OrderBy(x => x.Name)
            .ToListAsync();
    }

    public async Task<ProductType?> GetProductTypeByIdAsync(int id)
    {
        await _initializer.InitializeAsync();
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.ProductTypes.FindAsync(id);
    }

    public async Task SaveProductTypeAsync(ProductType productType)
    {
        await _initializer.InitializeAsync();
        await using var context = await _contextFactory.CreateDbContextAsync();

        var existing = productType.Id == 0
            ? null
            : await context.ProductTypes.FindAsync(productType.Id);

        if (existing is null)
        {
            context.ProductTypes.Add(productType);
        }
        else
        {
            existing.Name = productType.Name;
        }

        await context.SaveChangesAsync();
    }

    public async Task DeleteProductTypeAsync(int id)
    {
        await _initializer.InitializeAsync();
        await using var context = await _contextFactory.CreateDbContextAsync();
        var entity = await context.ProductTypes.FindAsync(id);
        if (entity is null)
        {
            return;
        }

        var hasProducts = await context.Products.AnyAsync(x => x.ProductTypeId == id);
        if (hasProducts)
        {
            throw new InvalidOperationException("Deze productsoort kan niet worden verwijderd zolang er producten aan gekoppeld zijn.");
        }

        context.ProductTypes.Remove(entity);
        await context.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<Product>> GetProductsAsync()
    {
        await _initializer.InitializeAsync();
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Products
            .Include(x => x.ProductType)
            .OrderBy(x => x.Name)
            .ToListAsync();
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        await _initializer.InitializeAsync();
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Products
            .Include(x => x.ProductType)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task SaveProductAsync(Product product)
    {
        await _initializer.InitializeAsync();
        await using var context = await _contextFactory.CreateDbContextAsync();

        var existing = product.Id == 0
            ? null
            : await context.Products.FirstOrDefaultAsync(x => x.Id == product.Id);

        if (existing is null)
        {
            product.StockAmount = product.StockAmount < 0 ? 0 : product.StockAmount;
            context.Products.Add(product);
        }
        else
        {
            existing.Name = product.Name;
            existing.Description = product.Description;
            existing.ProductTypeId = product.ProductTypeId;
            existing.StockAmount = product.StockAmount;
            existing.LastMovementDate = product.LastMovementDate;
        }

        await context.SaveChangesAsync();
    }

    public async Task DeleteProductAsync(int id)
    {
        await _initializer.InitializeAsync();
        await using var context = await _contextFactory.CreateDbContextAsync();
        var entity = await context.Products.FindAsync(id);
        if (entity is null)
        {
            return;
        }

        context.Products.Remove(entity);
        await context.SaveChangesAsync();
    }

    public async Task MoveProductAsync(int productId, int amount, MovementDirection direction, DateTime movementDate)
    {
        await _initializer.InitializeAsync();
        if (amount <= 0)
        {
            throw new InvalidOperationException("Amount moet groter zijn dan 0.");
        }

        await using var context = await _contextFactory.CreateDbContextAsync();
        var product = await context.Products.FirstOrDefaultAsync(x => x.Id == productId)
            ?? throw new InvalidOperationException("Product niet gevonden.");

        var stockDelta = direction == MovementDirection.Added ? amount : -amount;
        if (product.StockAmount + stockDelta < 0)
        {
            throw new InvalidOperationException("Onvoldoende voorraad om deze hoeveelheid uit de koelkast te halen.");
        }

        product.StockAmount += stockDelta;
        product.LastMovementDate = movementDate;

        context.ProductMovements.Add(new ProductMovement
        {
            ProductId = productId,
            Amount = amount,
            Direction = direction,
            MovementDate = movementDate
        });

        await context.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<InventoryOverviewItem>> GetInventoryOverviewAsync(int? productId, DateTime? asOfDate)
    {
        await _initializer.InitializeAsync();
        await using var context = await _contextFactory.CreateDbContextAsync();

        var productQuery = context.Products.Include(x => x.ProductType).AsQueryable();
        if (productId.HasValue)
        {
            productQuery = productQuery.Where(x => x.Id == productId.Value);
        }

        var products = await productQuery.ToListAsync();
        var movementsQuery = context.ProductMovements.AsQueryable();
        if (asOfDate.HasValue)
        {
            var cutoff = asOfDate.Value.Date.AddDays(1).AddTicks(-1);
            movementsQuery = movementsQuery.Where(x => x.MovementDate <= cutoff);
        }

        if (productId.HasValue)
        {
            movementsQuery = movementsQuery.Where(x => x.ProductId == productId.Value);
        }

        var movements = await movementsQuery.ToListAsync();

        var result = products
            .Select(product =>
            {
                var relevantMovements = movements.Where(x => x.ProductId == product.Id).ToList();
                var stock = relevantMovements.Sum(x => x.Direction == MovementDirection.Added ? x.Amount : -x.Amount);
                return new InventoryOverviewItem
                {
                    ProductName = product.Name,
                    ProductTypeName = product.ProductType?.Name ?? string.Empty,
                    StockAmount = stock,
                    LastMovementDate = relevantMovements
                        .OrderByDescending(x => x.MovementDate)
                        .Select(x => x.MovementDate)
                        .FirstOrDefault()
                };
            })
            .Where(x => x.StockAmount > 0)
            .OrderBy(x => x.ProductName)
            .ToList();

        return result;
    }

    public async Task<IReadOnlyList<DateTime>> GetAvailableMovementDatesAsync()
    {
        await _initializer.InitializeAsync();
        await using var context = await _contextFactory.CreateDbContextAsync();
        var dates = await context.ProductMovements
            .Select(x => x.MovementDate)
            .ToListAsync();

        return dates
            .Select(x => x.Date)
            .Distinct()
            .OrderByDescending(x => x)
            .ToList();
    }
}
