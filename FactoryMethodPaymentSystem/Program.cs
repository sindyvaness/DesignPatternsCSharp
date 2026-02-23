using System;

namespace FactoryMethodPaymentSystem
{
    partial class Program
    {
        static void Main(string[] args)
        {
            //PaymentFactory crediCard = new CrediCardPaymentFactory(); // here we select the type of payment
            //Payment checkout = new Payment(crediCard);
            //checkout.Checkout(150.00m);

            PaymentFactory payPal = new PayPalPaymentFactory();
            //Payment checkout2 = new Payment(payPal);
            //checkout2.Checkout(200.00m);

            Console.WriteLine($"{nameof(payPal)}");

        }

        public abstract class PaymentFactory
        {
             public abstract IPaymentProcessor CreatePaymentProcessor();
        }

        public class CrediCardPaymentFactory : PaymentFactory
        {
            public override IPaymentProcessor CreatePaymentProcessor()
            {
                return new CreaditCardPayment(); // this return a IPaymentProcessor -> CreaditCardPayment
            }
        }

        public class PayPalPaymentFactory : PaymentFactory
        {
            public override IPaymentProcessor CreatePaymentProcessor()
            {
                return new PayPalPayment(); // this return a IPaymentProcessor -> PayPalPayment
            }
        }

        public class Payment
        {
            private readonly IPaymentProcessor _paymentProcessor;

            public Payment(PaymentFactory paymentFactory)
            {
                _paymentProcessor = paymentFactory.CreatePaymentProcessor(); // at this point we do not know the type of payment
            }

            public void Checkout(decimal amount)
            {
                _paymentProcessor.ProcessPayment(amount);
            }
        }


    }
}
