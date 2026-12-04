public class PaymentProcessor
{

// In brackets: (Receives an object implementing the interface, Receives the payment amount.)
    public void ProcessPayment(IPaymentMethod payment, decimal amount)
    {
        if (amount > 0){
        payment.Pay(amount); //Take the payment object and call its Pay method using the amount provided."
        }
        else
        {
            throw new ArgumentException("Amount shoud be > 0");
        }
    }
}