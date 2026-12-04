
namespace EC.Domain.Repositories;

public interface IRepositoryFactory
{

    IRepository<Customer> Customer { get; }
}
