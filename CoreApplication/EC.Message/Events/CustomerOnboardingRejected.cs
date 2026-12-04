namespace EC.Message.Events;

public class CustomerOnboardingRejected
{
    public Guid CustomerId { get; set; }

    public Guid CorrelationId { get; set; }

    public string Reason { get; set; } = string.Empty;
}
