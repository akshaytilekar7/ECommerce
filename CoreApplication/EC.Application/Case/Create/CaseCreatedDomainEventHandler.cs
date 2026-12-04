using EC.Application.Common;
using EC.Domain.Events;
using EC.Message;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;

namespace EC.Application.Case.Create;

internal sealed class CaseCreatedDomainEventHandler : INotificationHandler<CaseCreatedDomainEvent>
{
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ICorrelationContext _correlationContext;
    private readonly ILogger<CaseCreatedDomainEventHandler> _logger;

    public CaseCreatedDomainEventHandler(IPublishEndpoint publishEndpoint, ICorrelationContext correlationContext, ILogger<CaseCreatedDomainEventHandler> logger)
    {
        _publishEndpoint = publishEndpoint;
        _correlationContext = correlationContext;
        _logger = logger;
    }

    public async Task Handle(CaseCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var caseCreatedEvent = new CaseCreatedEvent { CaseId = notification.CaseId, CorrelationId = _correlationContext.CorrelationId };

        _logger.LogInformation(
            "Publishing CaseCreatedEvent. CaseId={CaseId} CorrelationId={CorrelationId}",
            caseCreatedEvent.CaseId,
            caseCreatedEvent.CorrelationId);

        await _publishEndpoint.Publish(caseCreatedEvent, cancellationToken);
    }
}