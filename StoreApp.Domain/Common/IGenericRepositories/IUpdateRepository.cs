namespace StoreApp.Domain.Common.IGenericRepositories;

public interface IUpdateRepository<T>
{
    void Update(T entity);
}