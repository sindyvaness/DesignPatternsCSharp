using System;

namespace FactoryMethodPaymentSystem
{
    partial class Program
    {
        public class PayPalPayment : IPaymentProcessor
        {
            public void ProcessPayment(decimal amount)
            {
                Console.WriteLine($"Processing payment with PayPal for ${amount} dollars");
            }
        }
    }
}
