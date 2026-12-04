namespace EC.Application.Common;

public sealed class CorrelationContext : ICorrelationContext
{
    public Guid CorrelationId { get; set; }
}
