namespace EC.Message.Commands;

public class CloseCustomerAccountCommand
{
    public Guid CustomerId { get; set; }

    public Guid CorrelationId { get; set; }

    public string Reason { get; set; } = string.Empty;
}
