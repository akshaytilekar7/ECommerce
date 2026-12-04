namespace EC.Domain;

public class Address
{
    private Address() { }

    public Address(string city)
    {
        if(string.IsNullOrEmpty(city))
            throw new ArgumentException("City cannot be null or empty", nameof(city));

        City = city;
    }
    public string City { get;  private set; }
}
