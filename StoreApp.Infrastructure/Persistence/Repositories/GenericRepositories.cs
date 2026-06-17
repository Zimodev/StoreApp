using Microsoft.EntityFrameworkCore;
using StoreApp.Domain.Common.IGenericRepositories;

namespace StoreApp.Infrastructure.Persistence.Repositories;

public class GenericRepositories<T> :
IAddRepository<T>
,IReadRepository<T>
,IDeleteRepository<T>
,IUpdateRepository<T> where T : class

{
    protected readonly StoreAppDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepositories(StoreAppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }


    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public void Delete(T entity)
    {
        _dbSet.Remove(entity);
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
    }
}