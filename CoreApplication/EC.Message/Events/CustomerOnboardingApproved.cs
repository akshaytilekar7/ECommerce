namespace EC.Message.Events;

public class CustomerOnboardingApproved
{
    public Guid CustomerId { get; set; }

    public Guid CorrelationId { get; set; }
}
