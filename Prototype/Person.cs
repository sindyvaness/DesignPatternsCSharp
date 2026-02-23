// See https://aka.ms/new-console-template for more information
public class Person : ICloneable // Prototype Interface --> ICloneable
{
    // ConcretePrototype Class – Implements Prototype Interface (cloning method)
    public string Name { get; set; }
    public Address Address { get; set; }

    // shallow copy. If the object contains references to other objects, only the references are copied.
    // the objects will share the same internal objects.
    public object Clone() // from ICloneable
    {
        return (Person)this.MemberwiseClone();
    }

    // deep copy
    public Person DeepClone()
    {
        Person clonedPerson = (Person)this.MemberwiseClone();
        // clonedPerson.Address = new Address { City = this.Address.City }; // wrong way
        clonedPerson.Address = this.Address.Clone(); // correct way. This call the clone method of Address class
        return clonedPerson;
    }
}
