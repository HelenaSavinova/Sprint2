class Program
{
    public static void Main()
    {
        Console.WriteLine("Order Analyzer");
        Console.WriteLine("---------------");

        //First LINQ example: Where -> decides which items stay.
        List<int> numbers = new List<int> { 5, 12, 20, 8, 30 };
        //"From the numbers collection, keep every number greater than 10 
        // and store the result in largeNumbers."
        var largeNumbers = numbers.Where(number => number > 10);
        foreach (int num in largeNumbers)
        {
            Console.WriteLine(num);
        }

        //Second LINQ operation: Select -> decides what each item becomes.
        List<string> customers = new List<string> { "Anna", "John", "Maria" };
        var uppercaseNames = customers.Select(name => name.ToUpper());

        //Exercise
        Console.WriteLine("---------------");
        List<int> integers = new List<int>() { 10, 15, 20, 25, 30 };
        var numbersGreaterThanTen = integers.Where(number => number > 20);
        foreach (int number in numbersGreaterThanTen)
        {
            Console.WriteLine(number);
        }
        Console.WriteLine("---------------");
        var multipliedNumber = numbersGreaterThanTen.Select(number => number * 2);
        foreach (int number in multipliedNumber)
        {
            Console.WriteLine(number);
        }

        Console.WriteLine("-------Order Object--------");
        //"Create a list that stores Order objects."
        List<Order> orders = new List<Order>() {
    new Order {Id = 101, Customer = "Anna", Total = 150, Status = "Paid"},
    new Order {Id = 102, Customer = "John", Total = 75, Status = "Unpaid"},
    new Order {Id = 103, Customer = "Maria", Total = 250, Status = "Paid"},
    new Order {Id = 104, Customer = "David", Total = 50, Status = "Cancelled"},
    new Order {Id = 105, Customer = "Sarah", Total = 120, Status = "Unpaid"}
    };
        //Find all orders with a total greater than €100.
        var ordersGreaterThan100 = orders.Where(o => o.Total > 100);
        foreach (Order order in ordersGreaterThan100)
        {
            Console.WriteLine($"{order.Customer}: {order.Total}");
        }
        //LINQ operation 2: Find paid orders
        var paidOrders = orders.Where(order => order.Status == "Paid");
        foreach (Order order in paidOrders)
        {
            Console.WriteLine($"{order.Customer}: {order.Status}");
        }
        //Get only the customer names from the orders.   
        var customerNames = orders.Select(ord => ord.Customer);
        foreach (string name in customerNames)
        {
            Console.WriteLine(name);
        }
        //LINQ operation 4: Any -> "Does at least one item satisfy this condition?"
        //returns true: at least one matching item exists, or false no matching item exists.
        bool hasUnpaidOrders = orders.Any(order => order.Status == "Unpaid");
        Console.WriteLine(hasUnpaidOrders);

        //LINQ operation 5: All -> "Do all items satisfy this condition?"
        bool allOrdersArePositive = orders.All(order => order.Status == "Paid");
        Console.WriteLine(allOrdersArePositive);

        //String Exercise
        Console.WriteLine("-------Stringi--------");
        // string stringi = "Olena's strings are beautiful";
        // Console.WriteLine(stringi);
        // string stringPoly;

        // char c = stringi[1];
        // Console.WriteLine(c);


        // for (int i = 0; i < stringi.Length; i++)
        // {
        //     stringPoly[i] = stringi[stringi.Length-i];

        // }


        //Revert list int-ov exercise
        Decorate(() => RevertList(new List<int> {1,2,3,4,5}));
        Decorate(() => RevertList(new List<int> {10,20,30,40,50}));
        Decorate(() => Console.WriteLine("DDDRRTTGFGG"));




        //Revert one list int-ov exercise
        Console.WriteLine("-------One List int--------");
        List<int> originalListInt = new List<int> {10,20,30,40,50};
        int tmp;
        for (int i = 0; i < originalListInt.Count/2; i++)
        {   
            tmp = originalListInt[i];
            originalListInt[i] = originalListInt[originalListInt.Count -i -1];
            originalListInt[originalListInt.Count -i -1] = tmp;
        }

        foreach (int i in originalListInt)
        {
            Console.WriteLine(i);
        }

        int dd = TestMethod(c: 5, d: 6);
        Console.WriteLine(dd);

        //Exercise 
        Console.WriteLine(".........PrintReceitp.......");
        Console.WriteLine(PrintFormatReceipt(100.991m, (decimal d) => $"$ {d:0.00}"));
        Console.WriteLine(PrintFormatReceipt(20.00m, (decimal d) => $"€ {d*1.1m:0.00} (inc. tips)"));



    }
    static int TestMethod(int a=1, int b=1, int c=1, int d=1, int e=1)
    {
        return a+b+c+d+e;
    }

    static string PrintFormatReceipt(decimal dec, Func<decimal, string> printFormat)
    {
        return printFormat(dec);
    }

    static void RevertList(List<int> originalList)
    {
        List<int> revertedList = new List<int>();
        for (int i = 0; i < originalList.Count; i++)
        {
            revertedList.Add(originalList[originalList.Count - i - 1]);
        }

        foreach (int i in revertedList)
        {
            Console.WriteLine(i);
        }
    }
    static void Decorate(Action action)
    {
        Console.WriteLine(".................");
        action();
        Console.WriteLine(".................");
    }


}


public class Order
{
    public int Id { get; set; }
    public string Customer { get; set; }
    public decimal Total { get; set; }
    public string Status { get; set; }
}

