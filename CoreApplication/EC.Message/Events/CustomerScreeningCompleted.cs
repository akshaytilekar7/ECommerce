namespace EC.Message.Events;

public class CustomerScreeningCompleted
{
    public Guid CustomerId { get; set; }

    public Guid CorrelationId { get; set; }

    public ScreeningOutcome Outcome { get; set; }
}
