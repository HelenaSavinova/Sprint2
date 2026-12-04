
class Program
{
    static int Add(int first, int second)
    {
        return first + second;
    }
    //Add Method overload to use three params
    static int Add(int first, int second, int third)
    {
        return first + second + third;
    }

    static int Subtract(int first, int second)
    {
        return first - second;
    }

    static int Multiply(int first, int second)
    {
        return first * second;
    }

    //Running this method will bring System.DivideByZeroException in console
    // static int Divide(int first, int second)
    // {
    //    return first / second; 
    // }

    static double Divide(double first, double second)
    {
        if (second == 0)
        {
            throw new ArgumentException("Cannot divide by zero.");
        }
        return first / second;
    }

    //"If someone provides a message, print it. Otherwise, use Hello."
    static void PrintMessage(string message = "Hello")
    {
        Console.WriteLine(message);
    }

    // static decimal CalculatePrice(
    //     decimal price,
    //     decimal discountPercent = 0)
    // {
    //     decimal discount = price * discountPercent / 100;

    //     return price - discount;
    // }

    static void Increase(ref int number)
    {
        number = number + 1;
    }

    static void Increase(int number)
    {
        number = number + 1;
    }

    static decimal CalculatePrice(decimal price, decimal discountPercent = 0)
    {   
        if (discountPercent < 0 || discountPercent > 100)
        {
           throw new ArgumentException($"Invalid discount {discountPercent}%."); 
        }
        decimal dicountAmount = price * discountPercent /100;
        return price - dicountAmount;
    }

    static decimal CalculatePrice(decimal price, int amount, decimal discountPercent = 0)
    {
        decimal priceWithDiscont = CalculatePrice(price, discountPercent);
        decimal calculatedSum = priceWithDiscont * amount;
        return calculatedSum;
    }

    public static void Main()
    {
        Console.WriteLine("Day 1 - Calculator and Pricing");

        int answer = Add(10, 5);
        Console.WriteLine(answer);
        Console.WriteLine(Subtract(5, 10));
        Console.WriteLine(Multiply(4, 5));
    //    Console.WriteLine(Divide(10, 0));

        // This will print Welcome
        PrintMessage("Welcome");
        //This will print Hello
        PrintMessage();

        // Console.WriteLine(CalculatePrice(99.99m));
        // Console.WriteLine(CalculatePrice(69.99m, 20));

        //Method overload
        Console.WriteLine(Add(2, 3));
        Console.WriteLine(Add(2, 3, 4));

        // //Ref
        // int score = 10;
        // Increase(ref score);
        // Console.WriteLine(score);

        // //Out
        // int score1 = 10;
        // Increase(score1);
        // Console.WriteLine(score1);

        Console.WriteLine(CalculatePrice(100, 20));
        Console.WriteLine(CalculatePrice(50, 10));
        Console.WriteLine(CalculatePrice(200));

        Console.WriteLine(CalculatePrice(86.99m, 2, 20));
    }
}

