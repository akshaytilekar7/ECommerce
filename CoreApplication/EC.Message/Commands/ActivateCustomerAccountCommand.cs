namespace EC.Message.Commands;

public class ActivateCustomerAccountCommand
{
    public Guid CustomerId { get; set; }

    public Guid CorrelationId { get; set; }
}
