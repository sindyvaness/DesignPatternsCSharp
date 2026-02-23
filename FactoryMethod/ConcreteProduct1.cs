namespace FactoryMethod
{
    // Concrete Products provide various implementations of the Product
    // interface.
    class ConcreteProduct1 : IProduct
    {
        public string Operation()
        {
            // here the logic to handle the ConcreteProduct1
            return "{Result of ConcreteProduct1 operation}";
        }
    }

}
