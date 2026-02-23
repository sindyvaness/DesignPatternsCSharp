using System;

namespace FactoryMethodPaymentSystem
{
    partial class Program
    {
        public class CreaditCardPayment : IPaymentProcessor
        {
            public void ProcessPayment(decimal amount)
            {
                Console.WriteLine($"Processing payment with Credit Card for ${amount} dollars");
            }
        }
    }
}
