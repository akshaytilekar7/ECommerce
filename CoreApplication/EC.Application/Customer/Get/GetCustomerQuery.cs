using MediatR;

namespace EC.Application.Customer.Get;

public class GetCustomerQuery : IRequest<List<GetCustomerQueryResponse>>
{
}
