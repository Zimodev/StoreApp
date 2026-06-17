using StoreApp.Domain.Customers.Interfaces;
using Microsoft.EntityFrameworkCore;
using StoreApp.Domain.Customers.Entities;
using StoreApp.Domain.Customers.Shared;
using StoreApp.Domain.Common.Shared;

namespace StoreApp.Infrastructure.Persistence.Repositories;

public class CustomerRepository : GenericRepositories<Customer>,
ICustomerRepository

{
    public CustomerRepository(StoreAppDbContext context)
        : base(context)
    {

    }

    public async Task<Customer?> GetByEmailAsync(string email)
    {
        return await _context.Customers
        .FirstOrDefaultAsync(x => x.Email == email);
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _context.Customers
        .AnyAsync(x => x.Email == email);
    }

    public async Task<PagedResult<Customer>> GetPagedAsync(CustomerQuery customerQuery)
    {
        int skip = (customerQuery.Page - 1) * customerQuery.PageSize;

        var query = _context.Customers
        .AsNoTracking()
        .AsQueryable();

        if (!string.IsNullOrWhiteSpace(customerQuery.Search))
        {
            query = query.Where(x =>

            x.FullName.Contains(customerQuery.Search) ||
            x.Email.Contains(customerQuery.Search)
            );
        }

        var totalCount = await query.CountAsync();

        var items = await query
        .Skip(skip)
        .Take(customerQuery.PageSize)
        .ToListAsync();

        return new PagedResult<Customer>(items, totalCount);

    }


    public async Task<bool> HasOrdersAsync(int customerId)
    {
        return await _context.Orders
        .AnyAsync(o => o.CustomerId == customerId);
    }

}