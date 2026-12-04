using EC.Application.Case.Get;
using EC.Application.Dto;
using Microsoft.EntityFrameworkCore;

namespace EC.Persistance;

internal sealed class CaseReadService : ICaseReadService
{
    private readonly EcDbContext _dbContext;

    public CaseReadService(EcDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<GetCaseQueryResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return Query()
            .Where(c => c.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<List<GetCaseQueryResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        return Query().ToListAsync(cancellationToken);
    }

    // Projection: SQL selects only these columns; no Case entity is materialized or tracked.
    private IQueryable<GetCaseQueryResponse> Query()
    {
        return _dbContext.Cases
            .AsNoTracking()
            .Select(c => new GetCaseQueryResponse
            {
                Id = c.Id,
                Name = c.Name,
                CaseType = new CaseTypeDto
                {
                    Id = c.CaseType.Id,
                    Name = c.CaseType.Name
                },
                Address = new AddressDto
                {
                    City = c.Address.City
                }
            });
    }
}
