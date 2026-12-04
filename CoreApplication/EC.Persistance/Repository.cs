using EC.Domain;
using EC.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EC.Persistance;

public class Repository<TEntity> : IRepository<TEntity> where TEntity : BaseEntity
{
    private readonly EcDbContext _dbContext;

    public Repository(EcDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<TEntity> GetByIdAsync(object id)
    {
        var entity = await _dbContext.Set<TEntity>().FindAsync(id);

        if (entity is Case c)
        {
            await _dbContext.Entry(c).Reference(x => x.CaseType).LoadAsync();
        }

        return entity;
    }

    public async Task<IEnumerable<TEntity>> GetAllAsync()
    {
        IQueryable<TEntity> query = _dbContext.Set<TEntity>();

        if (typeof(TEntity) == typeof(Case))
        {
            query = (IQueryable<TEntity>)((IQueryable<Case>)query).Include(c => c.CaseType);
        }

        return await query.ToListAsync();
    }

    public async Task<TEntity> AddAsync(TEntity entity)
    {
        await _dbContext.Set<TEntity>().AddAsync(entity);
        return entity;
    }

    public async Task UpdateAsync(TEntity entity)
    {
      _dbContext.Entry(entity).State = EntityState.Modified;
    }

    public async Task DeleteAsync(object id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            _dbContext.Set<TEntity>().Remove(entity);
        }
    }
}
