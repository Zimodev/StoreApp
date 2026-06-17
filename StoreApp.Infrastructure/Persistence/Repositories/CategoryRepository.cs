using StoreApp.Domain.Categories.Interfaces;
using Microsoft.EntityFrameworkCore;
using StoreApp.Domain.Categories.Entities;
using StoreApp.Domain.Categories.Shared;
using StoreApp.Domain.Common.Shared;

namespace StoreApp.Infrastructure.Persistence.Repositories;

public class CategoryRepository : GenericRepositories<Category>,
ICategoryRepository
{
    public CategoryRepository(StoreAppDbContext context)
    : base(context)
    {

    }

    public async Task<bool> CategoryExistsAsync(string name)
    {
        return await _context.Categories
        .AnyAsync(c => c.Name == name);
    }

    public async Task<bool> CategoryExistsAsync(int id)
    {
        return await _context.Categories
        .AnyAsync(c => c.Id == id);
    }

    public async Task<PagedResult<Category>> GetPagedAsync
    (CategoryQuery categoryQuery)
    {
        int skip = (categoryQuery.Page - 1) * categoryQuery.PageSize;

        IQueryable<Category> query = _context.Categories
        .AsNoTracking();

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip(skip)
            .Take(categoryQuery.PageSize)
            .ToListAsync();

        return new PagedResult<Category>(items, totalCount);
    }
}