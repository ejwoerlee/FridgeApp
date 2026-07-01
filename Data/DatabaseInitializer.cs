using FridgeApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FridgeApp.Data;

public class DatabaseInitializer : IDatabaseInitializer
{
    private readonly IDbContextFactory<FridgeDbContext> _contextFactory;
    private readonly object _sync = new();
    private Task? _initializationTask;

    public DatabaseInitializer(IDbContextFactory<FridgeDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task InitializeAsync()
    {
        await GetOrCreateInitializationTask();
    }

    private Task GetOrCreateInitializationTask()
    {
        lock (_sync)
        {
            return _initializationTask ??= InitializeCoreAsync();
        }
    }

    private async Task InitializeCoreAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        await context.Database.EnsureCreatedAsync();

        if (await context.ProductTypes.AnyAsync())
        {
            return;
        }

        context.ProductTypes.AddRange(
            new ProductType { Name = "Groente" },
            new ProductType { Name = "Fruit" },
            new ProductType { Name = "Vlees" },
            new ProductType { Name = "Vleeswaren" });

        await context.SaveChangesAsync();
    }
}
