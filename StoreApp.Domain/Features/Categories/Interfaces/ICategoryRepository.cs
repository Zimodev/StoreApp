using StoreApp.Domain.Common.IGenericRepositories;
using StoreApp.Domain.Categories.Entities;
using StoreApp.Domain.Categories.Shared;
using StoreApp.Domain.Common.Shared;

namespace StoreApp.Domain.Categories.Interfaces;

public interface ICategoryRepository :
IAddRepository<Category>
{
    Task<bool> CategoryExistsAsync(string name);
    Task<bool> CategoryExistsAsync(int categoryId);
    Task<PagedResult<Category>> GetPagedAsync(CategoryQuery categoryQuery);

}