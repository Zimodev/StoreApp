using StoreApp.Domain.Common.IGenericRepositories;
using StoreApp.Domain.Customers.Entities;
using StoreApp.Domain.Customers.Shared;
using StoreApp.Domain.Common.Shared;

namespace StoreApp.Domain.Customers.Interfaces;

public interface ICustomerRepository : IUpdateRepository<Customer>,
IAddRepository<Customer>,
IDeleteRepository<Customer>,
IReadRepository<Customer>

{
    Task<Customer?> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
    Task<PagedResult<Customer>> GetPagedAsync(CustomerQuery customerQuery);
    Task<bool> HasOrdersAsync(int customerId);
}