using AutoMapper;
using EC.Domain.Repositories;
using MassTransit;
using MediatR;

namespace EC.Application.Case.Create;

internal class CaseCreateCommandHandler : IRequestHandler<CreateCaseCommand>
{
    private readonly IMapper _mapper;
    private readonly IRepository<Domain.Case> _caseRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CaseCreateCommandHandler(IUnitOfWork unitOfWork, IRepository<Domain.Case> caseRepository, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _caseRepository = caseRepository;
        _mapper = mapper;
    }

    public async Task Handle(CreateCaseCommand request, CancellationToken cancellationToken)
    {
        var caseAggregate = CaseAggregate.Create(request.Name, request.CaseType, request.City);

        await _caseRepository.AddAsync(caseAggregate.Case);
        // CorrelationId is read from the ambient ICorrelationContext in CaseCreatedDomainEventHandler,
        // not threaded through this command/aggregate/domain-event.

        // NOW as we implemented Domain Events, we can remove the publish event from here and let the domain event handle it.
        // await _publishEndPoint.Publish(new CaseCreatedEvent { CaseId = caseAggregate.Case.Id, CorrelationId = ... });
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
