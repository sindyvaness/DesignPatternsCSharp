// See https://aka.ms/new-console-template for more information
public class Address
{
    public string City { get; set; }

    public Address Clone() // withoud implementing ICloneable or any other interface
    {
        return new Address { City = this.City };
    }
}
