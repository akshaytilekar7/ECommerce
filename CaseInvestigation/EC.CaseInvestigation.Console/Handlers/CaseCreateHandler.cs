using EC.Message;
using EC.Message.Commands;
using MassTransit;

namespace EC.CaseInvestigation.Console.Handlers;

public class CaseCreateHandler : IConsumer<CaseCreatedEvent>
{
    private readonly ISendEndpointProvider _sendEndpointProvider;

    public CaseCreateHandler(ISendEndpointProvider sendEndpointProvider)
    {
        this._sendEndpointProvider = sendEndpointProvider;
    }

    public async Task Consume(ConsumeContext<CaseCreatedEvent> context)
    {
        try
        {
            System.Console.WriteLine($"CaseInvestigation Received CaseCreatedEvent and Trigger investigation searches for CaseId {context.Message.CaseId}");
            Thread.Sleep(8);
            System.Console.WriteLine($"CaseInvestigation Case created with ID: {context.Message.CaseId} and Correlation ID: {context.Message.CorrelationId}");

            System.Console.WriteLine($"Sending Command StartScreeningCommand with caseId: {context.Message.CaseId} and Correlation ID: {context.Message.CorrelationId}");

            await _sendEndpointProvider.Send(new StartScreeningCommand() { CaseId = context.Message.CaseId, CorrelationId = context.Message.CorrelationId });
        }
        catch (Exception ex)
        {

            throw;
        }
    }
}
