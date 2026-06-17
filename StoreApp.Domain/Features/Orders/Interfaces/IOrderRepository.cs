using StoreApp.Domain.Common.IGenericRepositories;
using StoreApp.Domain.Orders.Entities;
using StoreApp.Domain.Orders.Shared;
using StoreApp.Domain.Common.Shared;

namespace StoreApp.Domain.Orders.Interfaces;

public interface IOrderRepository :
IAddRepository<Order>,
IReadRepository<Order>
{
    Task<PagedResult<Order>> GetPagedAsync(OrderQuery orderQuery);
    Task<bool> ProductUsedAsync(int productId);
    Task<Order?> GetByIdWithDetailsAsync(int id);
}
