class Order
{
    long id;

    string orderNumber;
    User user;
    Product product;
    int amount;
    decimal bill;
    string status; //New, Process, Done, Cancel;

    public override string ToString()
    {
        //need to implement
    }
}


class User
{
    long id;
    string name;
    string notificationType;
}

class Product
{
    long id;
    
    string name;
    
    decimal price;
}

class OrderService
{
    private List<string> rawStringOrders = new()
    {
        "id, userId, productId, amount, bill, status",
    };

    private List<Order> orders;
    
    public OrderService()
    {
        //parse rawStringOrders to orders
    }

    public List<Order> getAllOrders();// -> Console.WriteLine

    public void printBigOrders(); // amount > 150 --> Console.WriteLine 
    public void printOrdersWithStatus(string type); //type  order.status - Console.WriteLine

    public void notifyCancelOrdersUsers()
    {
        //iterate trhought order, filter by cancel type, 
        //get notification type from user
        // ---> convert to notification obj (use getNoficationForOrder) 
        // ->  make corresponding Send
        // message should be: $"Dear {user.name} your order {order.number} has been Cancelled"
    }

    INotification getNotificationForOrder(Order order)
    {
        // order.user.notificationType --> Notifiction
        
    }
}

class UserService
{
    private List<string> rawStringUsers = new()
    {
        "id, name, notiticationType",
        //notifictationType: Email, Sms, Phone
    };

    private List<User> users;

    public UserService()
    {
        //parse process rawStringUsers to users
    }

    public List<User> getAllUsers();

    public User getUserById();
}

class ProductService
{
    private List<string> rawStringProducts = new()
    {
        "id, name, price"
        
    };
    
    private List<Product> products;

    public ProductService()
    {
        //parse rawStringProducts to products;
    }

    public List<Product> getAllProducts();

    public Product getProductById();
}

interface INotification{
    void Send(string message);
}

//implement Notifications
public class EmailNotification : INotification;
public class SmsNotification : INotification;
public class PhoneNotification : INotification;


//how to check - test in Main method do next 
// OrderService service = new();

// service.getAllOrders();
// service.notifyCancelOrdersUsers();
// service.printBigOrders();
// service.printOrdersWithStatus("New");
// service.printOrdersWithStatus("Done");
// service.printOrdersWithStatus("Process");
