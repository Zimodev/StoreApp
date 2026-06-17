using StoreApp.Domain.Common.IGenericRepositories;
using StoreApp.Domain.Products.Entities;
using StoreApp.Domain.Common.Shared;
using StoreApp.Domain.Products.Shared;

namespace StoreApp.Domain.Products.Interfaces;

public interface IProductRepository :
IAddRepository<Product>,
IUpdateRepository<Product>,
IDeleteRepository<Product>,
IReadRepository<Product>

{
    Task<bool> IsUsedByOrderAsync(int productId);
    Task<PagedResult<Product>> GetPagedAsync(ProductQuery productQuery);
}