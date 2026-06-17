using StoreApp.Domain.Common;

namespace StoreApp.Infrastructure.Persistence.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly StoreAppDbContext _context;

    public UnitOfWork(StoreAppDbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync
    (CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}