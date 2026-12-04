using EC.Domain;

public class CaseAggregate
{
    public Case Case { get; private set; } = null!;

    private CaseAggregate() { }

    public static CaseAggregate Create(string name, CaseTypeEnum caseType, string city)
    {
        var aggregate = new CaseAggregate
        {
            Case = new Case(name, caseType, city)
        };

        return aggregate;
    }
}