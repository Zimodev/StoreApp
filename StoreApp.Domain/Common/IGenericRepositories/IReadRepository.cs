namespace StoreApp.Domain.Common.IGenericRepositories;

public interface IReadRepository<T>
{
    Task<T?> GetByIdAsync(int id);
}