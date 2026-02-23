// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

// 3. In the Main method, we create instances of the Car class using the CarBuilder. We call the builder methods to set the desired properties of the car and then call GetCar to create the Car object. This allows us to create different configurations of the Car object by calling different combinations of builder methods.
Car myCar = new CarBuilder()
    .SetColor("Red")
    .SetDoors(4)
    .SetEngine("V6")
    .SetTransmision("Automatic")
    .GetCar();

// We can call all or some of the builder methods to create different configurations of the Car object. For example, we can create another car with different properties by calling only a subset of the builder methods, and the rest will take default values defined in the CarBuilder class.
Car myCar2 = new CarBuilder()
    .SetDoors(2)
    .SetEngine("V8")
    .SetTransmision("Manual")
    .GetCar();

Console.WriteLine($"My car is a {myCar.Color} car with {myCar.Doors} doors, a {myCar.Engine} engine, and {myCar.Transmition} transmision.");

Console.WriteLine($"My car 2 is a {myCar2.Color} car with {myCar2.Doors} doors, a {myCar2.Engine} engine, and {myCar2.Transmition} transmision.");

// Fluent Builder Pattern
// ---------------

// 1. The Car class represents the complex object that we want to create. It has several properties (Color, Doors, Engine, Transmition) that define the characteristics of a car. The constructor of the Car class takes these properties as parameters and initializes them.
public class Car
{
    public string Color { get; }
    public int Doors { get; }
    public string Engine { get; }
    public string Transmition { get; }

    public Car(string color, int doors, string engine, string transmition)
    {
        Color = color;
        Doors = doors;
        Engine = engine;
        Transmition = transmition;
    }
}


// 2. The CarBuilder class is the builder that constructs the Car object. It has private fields that correspond to the properties of the Car class, and it provides methods to set these fields. Each method returns the builder itself (this) to allow for method chaining. Finally, the GetCar method creates and returns a new Car object using the values that have been set on the builder.
public class CarBuilder
{
    private string _color = "Black"; // Default color
    private int _doors = 4;
    private string _engine;
    private string _transmition = "Manual";

    public CarBuilder SetColor(string color)
    {
        _color = color;
        return this;
    }


    // Returning the builder itself allows for method chaining, which is a common practice in the Builder pattern. This way, you can set multiple properties in a fluent and readable manner.
    public CarBuilder SetDoors(int doors)
    {
        _doors = doors;
        return this;
    }

    public CarBuilder SetEngine(string engine)
    {
        _engine = engine;
        return this;
    }

    public CarBuilder SetTransmision(string transmition)
    {
        _transmition = transmition;
        return this;
    }

    // The GetCar method constructs and returns a new Car object using the properties that have been set on the builder. This is the final step in the Builder pattern, where the complex object (Car) is created based on the configuration provided through the builder methods.
    public Car GetCar()
    {
        return new Car(_color, _doors, _engine, _transmition);
    }
}

