namespace EC.Message.Events;

public class IdVerificationCompleted
{
    public Guid CustomerId { get; set; }

    public Guid CorrelationId { get; set; }

    public IdVerificationOutcome Outcome { get; set; }
}