namespace Inventory;

public class Product
{
    public int Id { get; }
    public string Name { get; }
    public int Stock { get; private set; }

    public Product(int id, string name, int stock)
    {
        if (id <= 0)
        {
            throw new ArgumentException("ID must be positive.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is required.");
        }

        if (stock < 0)
        {
            throw new ArgumentException("Stock cannot be negative.");
        }

        Id = id;
        Name = name;
        Stock = stock;
    }

    public void AddStock(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException("Quantity must be positive.");
        }

        Stock += quantity;
    }
}