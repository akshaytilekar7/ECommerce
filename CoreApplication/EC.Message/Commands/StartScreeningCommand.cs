namespace EC.Message.Commands;

public class StartScreeningCommand
{
    public Guid CaseId { get; set; }

    public Guid CorrelationId { get; set; }
}
