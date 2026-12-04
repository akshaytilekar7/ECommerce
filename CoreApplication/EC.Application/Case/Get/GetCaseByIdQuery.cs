using EC.Application.Caching;
using MediatR;

namespace EC.Application.Case.Get;

public class GetCaseByIdQuery : IRequest<GetCaseQueryResponse?>, ICachedQuery
{
    public Guid Id { get; init; }

    public string CacheKey => $"case:{Id}";

    // TODO: read TTL from configuration via IOptions instead of hardcoding.
    public TimeSpan Expiration => TimeSpan.FromMinutes(5);
}
