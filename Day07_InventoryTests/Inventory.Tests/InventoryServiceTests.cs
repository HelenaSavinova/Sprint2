using System.ComponentModel.Design;
using System.IO.Pipelines;
using System.Security.Cryptography.X509Certificates;
using Inventory;
using Xunit;

namespace Inventory.Tests;

public class InventoryServiceTests
{
    [Fact]
    public void AddProduct_ProductIsAdded()
    {
        // Arrange
        InventoryService service = new InventoryService();

        Product product = new Product(101, "Keyboard", 10);

        // Act
        service.AddProduct(product);

        // Assert
        Product? result = service.FindProductById(101);

        Assert.NotNull(result);
        Assert.Equal("Keyboard", result.Name);
        Assert.Equal(10, result.Stock);
    }

    [Fact]
    public void AddingTest()
    {
        // Arrange
        InventoryService service = new InventoryService();
        Product product = new Product(102, "Mouse", 5);

        // Act  
        service.AddProduct(product);
        Product? result = service.FindProductById(102);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Mouse", result.Name);
    }

    [Fact]
    public void ProductDoesNotExistTest()
    {
        // Arrange
        InventoryService service = new InventoryService();

        // Act
        Product? product = service.FindProductById(999);

        // Assert
        Assert.Null(product);
    }

    [Fact]
    public void AddStock()
    {
        //Arrange
        Product product = new Product(103, "Test Name", 10);
        InventoryService service = new InventoryService();

        //Act
        service.AddProduct(product);
        service.AddStock(103, 5);

        //Assert
        Assert.Equal(15, product.Stock);
    }

    [Fact]
    public void LowStockProducts()
    {
        //Arrange
        InventoryService service = new InventoryService();
        Product keyboard = new Product(105, "Keyboard", 10);
        Product mouse = new Product(106, "Mouse", 2);
        Product monitor = new Product(107, "Monitor", 3);
        //Act
        
        service.AddProduct(keyboard);
        service.AddProduct(mouse);
        service.AddProduct(monitor);
        
        List<Product> products = service.GetLowStockProducts(5);
        //Assert
        Assert.Equal(2, products.Count);
        Assert.Contains(mouse, products);
        Assert.Contains(monitor, products);

        Assert.Equal(106, products[0].Id);
        Assert.Equal("Mouse", products[0].Name);
        Assert.Equal(2, products[0].Stock);

        Assert.Equal(107, products[1].Id);
        Assert.Equal("Monitor", products[1].Name);
        Assert.Equal(3, products[1].Stock);
    }

    [Fact]
    public void TwoProductsWithTheSameId()
    {
        //Arrange
        InventoryService service = new InventoryService();
        Product productOne = new Product(101, "Name", 10);
        Product productTwo = new Product(101, "NameTwo", 11);

        //Act
        service.AddProduct(productOne);
        
        //Assert
        Assert.Throws<InvalidOperationException>(() => service.AddProduct(productTwo));
        Assert.Equal(1, service.Count());
    }
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-10)]
    public void StockNegativeTesting(int stock)
    {
        //Arrange
        Product product = new Product(106, "Name", 10);

        //Act

        //Assert
        Assert.Throws<ArgumentException>(() => product.AddStock(stock));
        Assert.Equal(10, product.Stock);
    }

    [Fact]
    public void EmptyInventoryService()
    {
        //Arrange
        InventoryService service = new InventoryService();

        //Act
        List<Product> products = service.GetLowStockProducts(5);

        //Assert
        Assert.Empty(products);
        Assert.True(products.Count == 0);
    }


    [Theory]
    [InlineData(0, "Name", 10)]
    [InlineData(-1, "Name", 10)]
    [InlineData(108, "", 10)]
    [InlineData(109, "   ", 10)]
    [InlineData(110, "Name", -10)]

    public void NegativeTesting(int id, string name, int stock)
    {
        Assert.Throws<ArgumentException>(() => new Product(id, name, stock));
    }
}