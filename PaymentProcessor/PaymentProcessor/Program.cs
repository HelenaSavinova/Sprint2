using System.Diagnostics;
using System.Security.Principal;

Console.WriteLine("Hello, Payment Processor");

PaymentProcessor processor = new PaymentProcessor();

IPaymentMethod payingCash = new CashPayment();
IPaymentMethod payingCard = new CardPayment();
IPaymentMethod payingPayPall = new PayPallPayment();

// payingCash.Pay(100.00m);
// payingCard.Pay(200.00m);

processor.ProcessPayment(payingCash, 3000000.00m);
processor.ProcessPayment(payingCard, 10);
processor.ProcessPayment(payingPayPall, 0.005m);


//Exceptions
//int number = int.Parse("hello");
// int k = 0;
// int result = 10/ k;
// Console.WriteLine(result);


string input = "5";
if (int.TryParse("6", out int number))
{
    Console.WriteLine(number);
}
else
{
    Console.WriteLine("Invalid number.");
}

