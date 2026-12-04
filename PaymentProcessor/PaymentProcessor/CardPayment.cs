public class CardPayment : IPaymentMethod
{
    public void Pay(decimal account)
    {
        Console.WriteLine($"Pay {account} with a card");
    }
}