using EC.Domain.Events;

namespace EC.Domain;

public class Case : BaseEntity
{
    private Case()
    {
    }

    internal Case(string name, CaseTypeEnum caseType, string city)
    {
        Id = Guid.NewGuid();
        Name = name;
        CaseTypeId = (int)caseType;
        Address = new Address(city);

        AddDomainEvent(new CaseCreatedDomainEvent(Id));
    }

    public Guid Id { get; private set; }

    public string Name { get; set; } = null!;

    public CaseType CaseType { get; set; }

    public int CaseTypeId { get; set; }

    public Address Address { get; set; } = null!;

}

public class CaseType : BaseEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
}