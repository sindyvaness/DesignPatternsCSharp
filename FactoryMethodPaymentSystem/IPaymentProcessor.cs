namespace FactoryMethodPaymentSystem
{
    partial class Program
    {
        public interface IPaymentProcessor
        {
            void ProcessPayment(decimal amount);
        }
    }
}
