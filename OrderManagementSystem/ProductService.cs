public class ProductService
{
    List<Product> products = new List<Product>();

    public List<Product> ReturnAllProducts()
    {
        return products;
    }

    public Product? FindProductById(int id)
    {
        Product? pr = products.Find(product => product.Id == id);
        return pr;
    }
}