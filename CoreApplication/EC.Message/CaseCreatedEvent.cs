namespace EC.Message;

public class CaseCreatedEvent
{
    public Guid CaseId { get; set; }

    public Guid CorrelationId  { get; set; }

}
