namespace EC.Message.Commands;

public class ScreenCustomerCommand
{
    public Guid CustomerId { get; set; }

    public Guid CorrelationId { get; set; }
}
