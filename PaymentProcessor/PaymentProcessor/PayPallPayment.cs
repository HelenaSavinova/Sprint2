public class PayPallPayment : IPaymentMethod
{
       public void Pay(decimal account)
    {
        Console.WriteLine($"Pay {account} with a PayPall");
    }
}