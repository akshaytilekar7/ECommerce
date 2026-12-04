namespace EC.Domain;

public class Customer : BaseEntity
{
    public int Id { get; set; }

    public string Name { get; set; }

    private Address _address = null!;

    public Address Address => _address;

    public void SetAddress(Address address)
    {
        if (address is null)
            throw new ArgumentNullException(nameof(address));

        _address = address;
    }

}
