using EC.Message;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace EC.NotificationService.Handlers;

public class CaseCreateHandler : IConsumer<CaseCreatedEvent>
{
    private readonly ILogger<CaseCreateHandler> _logger;

    public CaseCreateHandler(ILogger<CaseCreateHandler> logger) => _logger = logger;

    public Task Consume(ConsumeContext<CaseCreatedEvent> context)
    {
        // uncomment code to test _error queue
        //throw new Exception("Error Exception - EC.NotificationService.Handlers - CaseCreateHandler : IConsumer<CaseCreatedEvent>");
        _logger.LogInformation(
            "Received CaseCreatedEvent, triggering investigation searches. CaseId={CaseId} CorrelationId={CorrelationId}",
            context.Message.CaseId,
            context.Message.CorrelationId);

        Thread.Sleep(5);

        _logger.LogInformation(
            "Case notification processed. CaseId={CaseId} CorrelationId={CorrelationId}",
            context.Message.CaseId,
            context.Message.CorrelationId);
        return Task.CompletedTask;
    }
}
