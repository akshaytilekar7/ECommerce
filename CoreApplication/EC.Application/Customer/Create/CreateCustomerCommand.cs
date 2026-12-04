using EC.Application.Dto;
using MediatR;

namespace EC.Application.Customer.Create;

public class CreateCustomerCommand : IRequest
{
    public CreateCustomerDto Customer { get; set; }
}
