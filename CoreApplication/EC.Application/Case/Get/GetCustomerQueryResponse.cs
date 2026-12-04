using EC.Application.Dto;

namespace EC.Application.Case.Get;

public class GetCaseQueryResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public CaseTypeDto CaseType { get; set; }
    public AddressDto Address { get; set; }
}
