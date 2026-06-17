using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using StoreApp.Infrastructure.Persistence.Repositories;
using StoreApp.Infrastructure.Persistence;
using StoreApp.Domain.Common;
using StoreApp.Infrastructure.Persistence.UnitOfWork;
using StoreApp.Domain.Customers.Interfaces;
using StoreApp.Domain.Categories.Interfaces;
using StoreApp.Domain.Products.Interfaces;
using StoreApp.Domain.Orders.Interfaces;


namespace StoreApp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddDbContext<StoreAppDbContext>(options =>
        {
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"));
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();

        return services;
    }
}