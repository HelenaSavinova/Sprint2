Console.WriteLine("Hello, My new Ban Account");
Console.WriteLine("............................");

MyBankAccount BankAccountJN = new MyBankAccount("Jack Nicolson");

Console.WriteLine(BankAccountJN.AccountOwnerName);
BankAccountJN.Balance = 1000;
Console.WriteLine(BankAccountJN.Balance);

BankAccountJN.Deposit(1000);
BankAccountJN.Withdraw(100);

Console.WriteLine(BankAccountJN.Balance); // Balance after Jack Nicolson bought a sandwich

Console.WriteLine(BankAccountJN.AccountInfo());

Console.WriteLine($"...........{MyBankAccount.BankName}.................");
MyBankAccount BankAccountBP = new MyBankAccount("Brad Pitt");
BankAccountBP.Balance = 10000; //Oh, BP is reach
BankAccountBP.Deposit(1000.77m);
BankAccountBP.Withdraw(100.64m);

Console.WriteLine(BankAccountBP.Balance);
Console.WriteLine(BankAccountBP.AccountInfo());