namespace StoreApp.Domain.Common.IGenericRepositories;

public interface IAddRepository<T>
{
    Task AddAsync(T entity);
}