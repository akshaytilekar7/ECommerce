namespace EC.Application.Common;

/// <summary>
/// Scoped (per-request) holder for the current CorrelationId. Set once by CorrelationIdMiddleware,
/// read later by anything that needs it (e.g. CaseCreatedDomainEventHandler) without threading it
/// through command/aggregate/domain-event parameters.
/// </summary>
public interface ICorrelationContext
{
    Guid CorrelationId { get; set; }
}
