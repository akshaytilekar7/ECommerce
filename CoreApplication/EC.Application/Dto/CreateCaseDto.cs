using EC.Domain;

namespace EC.Application.Dto;

public class CreateCaseDto
{
    public string Name { get; set; }
    public CaseTypeEnum CaseType { get; set; }
    public AddressDto Address { get; set; }
}
