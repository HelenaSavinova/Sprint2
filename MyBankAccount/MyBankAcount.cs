using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

public class MyBankAccount
{
    public string AccountOwnerName {set; get;}

    public decimal Balance {set; get;}

    public static string BankName = "SUPER Bank";

    public MyBankAccount(string name)
    {   
        AccountOwnerName = name;
        Balance = 0;
    }

    public decimal Deposit(decimal deposit)
    {
        Balance = Balance + deposit;
        return Balance;
    }

    public decimal Withdraw(decimal withdraw)
    {
        Balance = Balance - withdraw;
        return Balance;
    }

    public string AccountInfo()
    {
        return $"{AccountOwnerName} has {Balance} euro on the account in {BankName}";
    }
}