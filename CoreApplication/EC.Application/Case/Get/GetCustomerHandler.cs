using MediatR;

namespace EC.Application.Case.Get;

public class GetCaseQueryHandler : IRequestHandler<GetCaseQuery, List<GetCaseQueryResponse>>
{
    private readonly ICaseReadService _readService;

    public GetCaseQueryHandler(ICaseReadService readService)
    {
        _readService = readService;
    }

    public Task<List<GetCaseQueryResponse>> Handle(GetCaseQuery request, CancellationToken cancellationToken)
    {
        return _readService.GetAllAsync(cancellationToken);
    }
}
