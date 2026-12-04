namespace EC.Application.Case.Get;

/// <summary>
/// Read side (CQRS): returns DTOs directly, no domain entities, no tracking, no AutoMapper.
/// Implemented in EC.Persistance.
/// </summary>
public interface ICaseReadService
{
    Task<GetCaseQueryResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<List<GetCaseQueryResponse>> GetAllAsync(CancellationToken cancellationToken);
}
