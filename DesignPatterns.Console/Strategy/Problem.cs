namespace DesignPatterns.Strategy
{
    // The Strategy pattern is used when you have multiple ways to perform an operation,
    // and you want to switch between them in runtime (Without changing the code)
    //
    // Problem: When different algorithms are implemented using conditional statements (if/switch),
    // adding a new algorithm requires modifying existing code witch violates the Open/Closed Principle
    // and adds maintainability headaches.
    //
    // The Strategy pattern solves this by encapsulating each algorithm in a separate class
    // and allowing them to be interchangeable

    #region Problem Example

    public record CreditCard(string cardNumber, string expiryDate, string cvv);
    public record PayPal(string email, string password);

    public class PaymentService
    {
        public int Cost { get; set; }
        public bool IncludeDelivery { get; set; }

        // The problem with this approach is that adding a new payment type requires
        // modifying this method (Open/Closed Principle violation)
        public void ProcessOrder<TPayment>(TPayment paymentType) where TPayment : class
        {
            if (paymentType.GetType() == typeof(CreditCard))
            {
                // Logic to process credit card payment
            }

            else if (paymentType.GetType() == typeof(PayPal))
            {
                // Logic to process PayPal payment
            }

            // 100 more payment methods would require adding 100 more if statements, making this method
            // very hard to maintain
        }

        public int GetTotal()
        {
            return IncludeDelivery ? Cost + 10 : Cost;
        }
    }

    // To fix that we need to place each payment method in its own class making this class responsible for
    // a particualr payment strategy. Additionally these classes should be easily interchangeable by one another

    #endregion
}
