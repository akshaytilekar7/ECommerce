using EC.Application.Dto;

namespace EC.Application.Customer.Get;

public class GetCustomerQueryResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
    public AddressDto Address { get; set; }
}
