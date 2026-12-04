using System.Linq;

namespace Inventory;

public class InventoryService
{
    private readonly List<Product> _products = new List<Product>();

    public void AddProduct(Product product)
    {
        if (_products.Any(p => p.Id == product.Id))
        {
            throw new InvalidOperationException(
                "Product ID already exists.");
        }

        _products.Add(product);
    }

    public Product? FindProductById(int id)
    {
        return _products.FirstOrDefault(p => p.Id == id);
    }

    public void AddStock(int id, int quantity)
    {
        Product? product = FindProductById(id);

        if (product == null)
        {
            throw new InvalidOperationException(
                "Product was not found.");
        }

        product.AddStock(quantity);
    }

    public List<Product> GetLowStockProducts(int threshold)
    {
        return _products
            .Where(p => p.Stock < threshold)
            .ToList();
    }

    public int Count()
    {
       return _products.Count;
    }
}