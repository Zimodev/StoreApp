using StoreApp.Domain.Orders.Interfaces;
using Microsoft.EntityFrameworkCore;
using StoreApp.Domain.Orders.Entities;
using StoreApp.Domain.Orders.Shared;
using StoreApp.Domain.Common.Shared;

namespace StoreApp.Infrastructure.Persistence.Repositories;

public class OrderRepository : GenericRepositories<Order>,
IOrderRepository

{
    public OrderRepository(StoreAppDbContext context)
        : base(context)
    {

    }

    public async Task<bool> ProductUsedAsync(int productId)
    {
        return await _context.OrderItems
        .AnyAsync(i => i.ProductId == productId);
    }

    public async Task<PagedResult<Order>> GetPagedAsync(OrderQuery query)
    {
        var ordersQuery = _context.Orders
            .Include(o => o.Items)
            .AsNoTracking()
            .AsQueryable();


        if (query.CustomerId.HasValue)
        {
            ordersQuery = ordersQuery
                .Where(o => o.CustomerId == query.CustomerId.Value);
        }


        if (query.FromDate.HasValue)
        {
            ordersQuery = ordersQuery
                .Where(o => o.CreatedAt >= query.FromDate.Value);
        }


        if (query.ToDate.HasValue)
        {
            ordersQuery = ordersQuery
                .Where(o => o.CreatedAt <= query.ToDate.Value);
        }

        var totalCount = await ordersQuery.CountAsync();

        var items = await ordersQuery
            .OrderByDescending(o => o.CreatedAt)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return new PagedResult<Order>(items, totalCount);
    }

    public async Task<Order?> GetByIdWithDetailsAsync(int id)
    {
        return await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Items)
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id);
    }


}