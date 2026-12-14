using CustomAdoNetDataService.Data;
using CustomAdoNetDataService.Models;
using Microsoft.Extensions.Caching.Memory;

namespace CustomAdoNetDataService.Services;

public sealed class ProductService(ProductRepository repository, IMemoryCache cache)
{
    private const string AllKey = "products:all";
    private static string ItemKey(int id) => $"products:{id}";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);

    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct)
    {
        if (cache.TryGetValue(AllKey, out IReadOnlyList<Product>? cached) && cached is not null)
            return cached;
        var products = await repository.GetAllAsync(ct);
        cache.Set(AllKey, products, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = CacheDuration, Size = 1
        });
        return products;
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken ct)
    {
        if (cache.TryGetValue(ItemKey(id), out Product? cached)) return cached;
        var product = await repository.GetByIdAsync(id, ct);
        if (product is not null)
            cache.Set(ItemKey(id), product, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = CacheDuration, Size = 1
            });
        return product;
    }

    public async Task<Product> CreateAsync(string name, decimal price, CancellationToken ct)
    {
        var created = await repository.CreateAsync(name, price, ct);
        Invalidate(created.Id);
        return created;
    }

    public async Task<bool> UpdateAsync(int id, string name, decimal price, CancellationToken ct)
    {
        var updated = await repository.UpdateAsync(id, name, price, ct);
        if (updated) Invalidate(id);
        return updated;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        var deleted = await repository.DeleteAsync(id, ct);
        if (deleted) Invalidate(id);
        return deleted;
    }

    private void Invalidate(int id)
    {
        cache.Remove(AllKey);
        cache.Remove(ItemKey(id));
    }
}
