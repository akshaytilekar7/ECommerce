using EC.Domain.Repositories;

namespace EC.Persistance;

public class UnitOfWork : IUnitOfWork
{
    private readonly EcDbContext _dbContext;

    public UnitOfWork(EcDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
