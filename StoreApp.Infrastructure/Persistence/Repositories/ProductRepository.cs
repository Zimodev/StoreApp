using StoreApp.Domain.Products.Interfaces;
using Microsoft.EntityFrameworkCore;
using StoreApp.Domain.Products.Entities;
using StoreApp.Domain.Products.Shared;
using StoreApp.Domain.Common.Shared;

namespace StoreApp.Infrastructure.Persistence.Repositories;

public class ProductRepository : GenericRepositories<Product>,
IProductRepository
{
    public ProductRepository(StoreAppDbContext context)
    : base(context)
    {

    }

    public async Task<bool> IsUsedByOrderAsync(int productId)
    {
        return await _context.OrderItems
        .AnyAsync(o => o.ProductId == productId);

    }

    public async Task<PagedResult<Product>> GetPagedAsync
    (ProductQuery productQuery)
{
    var query = _context.Products
        .AsNoTracking()
        .AsQueryable();

    if (!string.IsNullOrWhiteSpace(productQuery.Name))
    {
        query = query.Where(p => p.Name.Contains(productQuery.Name));
    }

    if (productQuery.MinPrice.HasValue)
    {
        query = query.Where(p => p.Price >= productQuery.MinPrice.Value);
    }

    if (productQuery.MaxPrice.HasValue)
    {
        query = query.Where(p => p.Price <= productQuery.MaxPrice.Value);
    }

    if (productQuery.CategoryId.HasValue)
    {
        query = query.Where
        (p => p.CategoryId == productQuery.CategoryId.Value);
    }


    query = productQuery.SortByPriceAsc
        ? query.OrderBy(p => p.Price)
        : query.OrderByDescending(p => p.Price);

    var totalCount = await query.CountAsync();

    var skip = (productQuery.Page - 1) * productQuery.PageSize;

    var items = await query
        .Skip(skip)
        .Take(productQuery.PageSize)
        .ToListAsync();

    return new PagedResult<Product>(items, totalCount);
}

}