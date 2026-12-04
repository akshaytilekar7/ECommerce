using AutoMapper;
using EC.Domain.Repositories;
using MediatR;

namespace EC.Application.Customer.Create;

internal class CreateCustomerHandler : IRequestHandler<CreateCustomerCommand>
{
    private readonly IMapper _mapper;
    private readonly IRepository<Domain.Customer> _customerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCustomerHandler(IUnitOfWork unitOfWork, IRepository<Domain.Customer> customerRepository, IMapper mapper)
    {
        _unitOfWork = unitOfWork;   
        _customerRepository = customerRepository;
        _mapper = mapper;
    }
    public async Task Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = _mapper.Map<Domain.Customer>(request.Customer);
        var address = _mapper.Map<Domain.Address>(request.Customer.Address);

        customer.SetAddress(address);

        await _customerRepository.AddAsync(customer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

}
