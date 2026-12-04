using MediatR;

namespace EC.Domain.Events;

public abstract class BaseDomainEvent: INotification
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
