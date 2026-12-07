public class Order
{   
    public int Id {get; set;}

    public string OrderNumber {get; set;}

    public User User {get; set;}

    public Product Product {get; set;}

    public int Amount {get; set;}

    public decimal Bill {get; set;}

    public string Status {get; set;}

    public Order(int id, string orderNumber, User user, Product product, int amount, decimal bill, string status)
    {
        Id = id;
        OrderNumber = orderNumber;
        User = user;
        Product = product;
        Amount = amount;
        Bill = bill; 
        Status = status;
    }

    public override string ToString()
    {
        return $"Order #{OrderNumber} | User: {User.Name} | Product: {Product.Name} | Amount: {Amount} | Bill: {Bill} | Status: {Status}";
    }
}