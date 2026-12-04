public class BankAccount
{
    public string Owner {get; private set;} //We can not set owner name directly, 
    //only using the method BankAccount
    public decimal Balance {get; private set;} //In this BankAccount class we can access Balance
    // and set it  =5000, outside of the class (in program.cs) - not.

//"When a new bank account is created, receive the owner's name, 
// save it, and set the starting balance to zero."
    public BankAccount(string owner)
    {
        Owner = owner;
        Balance = 0;
    }

    //Methods for deposits
    public void Deposit(decimal amount)
    {
         if (amount <= 0)
         { 
            //throw means stop this operation and report a problem.
            throw new ArgumentException("Amount must be positive.");
         }
        Balance = Balance + amount;
    }

    //Methods to Withdraw money
    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be positive.");
        }
        if (amount > Balance)
        {
            throw new ArgumentException("Insufficient balance.");
        }
        Balance = Balance - amount;
    }
}