namespace StoreApp.Domain.Common.IGenericRepositories;

public interface IDeleteRepository<T>
{
    void Delete(T entity);
}