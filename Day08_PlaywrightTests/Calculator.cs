public class Calculator
{
    Dictionary<string, string> products = new Dictionary<string, string>();

    public Calculator(Dictionary<string, string> dictio)
    {
         products = dictio;
    }

    public decimal CalculateTotalPrice(string productName, int quantity)
    {   
        Console.WriteLine($"YYYYYYYYYY{products.Count}");
     foreach (KeyValuePair<string,string> p in products)
        {
            Console.WriteLine($"TTTTTTTTTTT {p.Key} - {p.Value}");
        }
     if (!products.TryGetValue(productName, out string price))
    {
        throw new Exception($"Product '{productName}' not found!");
    }
    
    decimal productPrice = decimal.Parse(price);

    decimal totalPrice = productPrice * quantity;

    return totalPrice;
    }
}