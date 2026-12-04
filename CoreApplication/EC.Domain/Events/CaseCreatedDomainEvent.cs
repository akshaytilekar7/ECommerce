namespace EC.Domain.Events;

public sealed class CaseCreatedDomainEvent : BaseDomainEvent
{
    public CaseCreatedDomainEvent(Guid caseId)
    {
        CaseId = caseId;
    }

    public Guid CaseId { get; }
}
