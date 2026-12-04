using MediatR;

namespace EC.Application.Case.Get;

internal sealed class GetCaseByIdQueryHandler : IRequestHandler<GetCaseByIdQuery, GetCaseQueryResponse?>
{
    private readonly ICaseReadService _readService;

    public GetCaseByIdQueryHandler(ICaseReadService readService)
    {
        _readService = readService;
    }

    public Task<GetCaseQueryResponse?> Handle(GetCaseByIdQuery request, CancellationToken cancellationToken)
    {
        return _readService.GetByIdAsync(request.Id, cancellationToken);
    }
}
