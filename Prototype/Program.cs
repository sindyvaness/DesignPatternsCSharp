// See https://aka.ms/new-console-template for more information
Console.WriteLine("Prototype very basic example ;) ");

Person person1 = new Person
{
    Name = "John",
    Address = new Address { City = "New York" }
};

Person person2 = (Person)person1.Clone(); // Shallow copy
person2.Name = "Jane";
person2.Address.City = "Los Angeles"; // Modifying the address of the person1, because Clone is copying the reference

Console.WriteLine($"Person 1: {person1.Name}, City: {person1.Address.City}"); // John, Los Angeles
Console.WriteLine($"Person 2: {person2.Name}, City: {person2.Address.City}"); // Jane, Los Angeles

Person person3 = person1.DeepClone(); // Deep copy
person3.Name = "Mike";
person3.Address.City = "Chicago"; // Modifying the address of person3, does not affect person1

Console.WriteLine($"Person 3: {person3.Name}, City: {person3.Address.City}"); // John, Los Angeles