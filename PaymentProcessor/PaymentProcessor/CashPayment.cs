public class CashPayment : IPaymentMethod
{
    public void Pay(decimal account)
    {
          Console.WriteLine($"Pay {account} with a cash");
    }
    public void EmptyMethod()
    {
    }

}