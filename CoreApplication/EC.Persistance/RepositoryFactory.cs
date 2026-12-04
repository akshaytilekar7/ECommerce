using EC.Domain;
using EC.Domain.Repositories;

namespace EC.Persistance;

public class RepositoryFactory : IRepositoryFactory
{
    private readonly EcDbContext _dbContext;
    public RepositoryFactory(EcDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public IRepository<Customer> Customer =>  new Repository<Customer>(_dbContext);
}
