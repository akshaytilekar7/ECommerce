using EC.Domain;
using MediatR;

namespace EC.Application.Case.Create;

public class CreateCaseCommand : IRequest
{
    public string Name { get; set; }
    public CaseTypeEnum CaseType { get; set; }
    public string City { get; set; }
}
