using AutoMapper;
using EC.Domain.Repositories;
using MediatR;

namespace EC.Application.Customer.Get;

public class GetCustomerQueryHandler : IRequestHandler<GetCustomerQuery, List<GetCustomerQueryResponse>>
{
    private readonly IRepositoryFactory _repositoryFactory;
    private readonly IMapper _mapper;

    public GetCustomerQueryHandler(IRepositoryFactory repositoryFactory, IMapper mapper)
    {
        _repositoryFactory = repositoryFactory;
        _mapper = mapper;
    }

    public async Task<List<GetCustomerQueryResponse>> Handle(GetCustomerQuery request, CancellationToken cancellationToken)
    {
        var clients = await _repositoryFactory.Customer.GetAllAsync();

        List<GetCustomerQueryResponse> result = _mapper.Map<List<GetCustomerQueryResponse>>(clients);

        return result;
    }
}
