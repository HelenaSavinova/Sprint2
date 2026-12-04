Console.WriteLine("Bank Account Application");

BankAccount account = new BankAccount("Anna");

Console.WriteLine($"Owner: {account.Owner}");
Console.WriteLine($"Balance: {account.Balance}");

//Incapsulation of the Balance property {get; private set;}
//account.Balance = 5000;

//User adds money to the account
account.Deposit(100);
account.Deposit(50);
Console.WriteLine(account.Balance);

//User withdraws money from the account
account.Withdraw(150.00m);
Console.WriteLine(account.Balance);

Console.WriteLine("................................");
Customer customer = new Customer("Anton");
BankAccountCustomer accountCustomer = new BankAccountCustomer(customer);

//Access the AccountOwner belonging to the account, 
// then access the Name belonging to that customer."
Console.WriteLine(accountCustomer.PrintBalance());

Console.WriteLine("................................");
Customer customer2 = new Customer("Olena");
BankAccountCustomer accountCustomer2 = new BankAccountCustomer(customer2);
Console.WriteLine(accountCustomer2.PrintBalance());