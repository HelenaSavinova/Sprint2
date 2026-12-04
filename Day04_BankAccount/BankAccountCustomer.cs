public class BankAccountCustomer
{
//account now stores an entire Customer object instead of just a name.

    public static string BankName = "Anton Bank";
    public Customer AccountOwner {get; private set;}

    public decimal Balance {get; private set;}

    public BankAccountCustomer(Customer customer)
    {
        AccountOwner = customer;
        Balance = 0;
    }

    public string PrintBalance()
    {
        return $"{AccountOwner.Name} has Balance {Balance} in {BankName}";
    }

    
}