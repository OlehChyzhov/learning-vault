namespace DesignPatterns.Strategy.DynamicStrategy
{
    // Interface for the payment strategy implementations. Makes it easy to add
    // and interchange new payment methods. Adds Open/Closed Principle
    public interface IPaymentStrategy
    {
        void Pay(int amount);

    }

    // Concrete implementation of the payment strategy for credit card payments.
    // Adds Single Responsibility Principle by making this class responsible for a particular payment strategy
    public class PaymentByCard : IPaymentStrategy
    {
        public void Pay(int amount)
        {
            Console.WriteLine($"Paid {amount} using Card");
        }
    }

    // Concrete implementation of the payment strategy for PayPal payments.
    // Adds Single Responsibility Principle by making this class responsible for a particular payment strategy
    public class PaymentByPayPal : IPaymentStrategy
    {
        public void Pay(int amount)
        {
            Console.WriteLine($"Paid {amount} using PayPal");
        }
    }

    public class PaymentService
    {
        private IPaymentStrategy _paymentStrategy;

        public PaymentService(IPaymentStrategy paymentStrategy)
        {
            _paymentStrategy = paymentStrategy;
        }

        public int Cost { get; set; }
        public bool IncludeDelivery { get; set; }

        // The method for changing payment strategy at runtime
        public void SetPaymentStrategy(IPaymentStrategy paymentStrategy)
        {
            _paymentStrategy = paymentStrategy;
        }

        // The method for processing now short.
        public void ProcessOrder()
        {
            _paymentStrategy.Pay(GetTotal());
        }

        public int GetTotal()
        {
            return IncludeDelivery ? Cost + 10 : Cost;
        }
    }

    public static class DynamicStrategy_Example
    {
        public static void Run()
        {
            var paymentService = new PaymentService(new PaymentByCard());

            // Paid 110 using Card
            paymentService.Cost = 100;
            paymentService.IncludeDelivery = true;
            paymentService.ProcessOrder();

            // Paid 110 using PayPal
            paymentService.SetPaymentStrategy(new PaymentByPayPal());
            paymentService.ProcessOrder();
        }
    }
}
