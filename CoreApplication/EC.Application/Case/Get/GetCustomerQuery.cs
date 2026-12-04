using MediatR;

namespace EC.Application.Case.Get;

public class GetCaseQuery : IRequest<List<GetCaseQueryResponse>>
{
}
