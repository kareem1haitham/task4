using System;
using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Xml.Linq;

public class Account
{
    private string name;
    private double balance;

    public string Name { get { return name; } }
    public double Balance { get { return balance; } }

    public Account(string name = "Unnamed Account", double balance = 0.0)
    {
        this.name = name;
        this.balance = balance;
    }

    public virtual bool Deposit(double amount)
    {
        if (amount < 0)
            return false;

        balance += amount;
        return true;
    }

    public virtual bool Withdraw(double amount)
    {
        if (balance - amount >= 0)
        {
            balance -= amount;
            return true;
        }
        else
        {
            return false;
        }
    }

    public virtual double GetBalance()
    {
        return balance;
    }

    public override string ToString()
    {
        return $"[Account: {name}: {balance}]";
    }
}

public static class AccountUtil
{
     public static void Display(List<Account> accounts)
    {
        Console.WriteLine("\n=== Accounts ==========================================");
        foreach (var acc in accounts)
        {
            Console.WriteLine(acc);
        }
    }

    public static void Deposit(List<Account> accounts, double amount)
    {
        Console.WriteLine("\n=== Depositing to Accounts =================================");
        foreach (var acc in accounts)
        {
            if (acc.Deposit(amount))
                Console.WriteLine($"Deposited {amount} to {acc}");
            else
                Console.WriteLine($"Failed Deposit of {amount} to {acc}");
        }
    }

    public static void Withdraw(List<Account> accounts, double amount)
    {
        Console.WriteLine("\n=== Withdrawing from Accounts ==============================");
        foreach (var acc in accounts)
        {
            if (acc.Withdraw(amount))
                Console.WriteLine($"Withdrew {amount} from {acc}");
            else
                Console.WriteLine($"Failed Withdrawal of {amount} from {acc}");
        }
    }
}

public class SavingsAccount : Account
{
    public decimal InterestRate { get; set; }

    public SavingsAccount(string name, double balance, decimal interestRate)
        : base(name, balance)
    {
        InterestRate = interestRate;
    }

    public override string ToString()
    {
        return $"[SavingsAccount: {Name}, Balance={Balance}, InterestRate={InterestRate}%]";
    }
}

public class CheckingAccount : Account
{
    private const double WithdrawalFee = 1.50;

    public CheckingAccount(string name, double balance)
        : base(name, balance) { }

    public override bool Withdraw(double amount)
    {
        double totalAmount = amount + WithdrawalFee;
        return base.Withdraw(totalAmount);
    }

    public override string ToString()
    {
        return $"[CheckingAccount: {Name}, Balance={Balance}]";
    }
}
public class TrustAccount : SavingsAccount
{
    private int withdrawalsThisYear = 0;   
    private const int MaxWithdrawals = 3;  
    private const double MaxWithdrawPercent = 0.20; // 20%

    public TrustAccount(string name, double balance, decimal interestRate)
        : base(name, balance, interestRate)
    {
    }

    public override bool Deposit(double amount)
    {
        if (amount >= 5000)
        {
           
            base.Deposit(amount + 50);
            return true;
        }
        else
        {
            return base.Deposit(amount);
        }
    }

    public override bool Withdraw(double amount)
    {
        double balance = GetBalance();

       
        if (withdrawalsThisYear >= MaxWithdrawals)
        {
            Console.WriteLine("Withdrawal denied: Exceeded maximum number of withdrawals for the year.");
            return false;
        }

        
        if (amount > balance * MaxWithdrawPercent)
        {
            Console.WriteLine("Withdrawal denied: Cannot withdraw more than 20% of balance.");
            return false;
        }

        if (base.Withdraw(amount))
        {
            withdrawalsThisYear++;
            return true;
        }

        return false;
    }

    public override string ToString()
    {
        return $"[TrustAccount: {Name}, Balance={Balance}, InterestRate={InterestRate}%, Withdrawals={withdrawalsThisYear}]";
    }
}


class Program
{
    static void Main()
    {
        // Accounts
        var accounts = new List<Account>();
        accounts.Add(new Account());
        accounts.Add(new Account("Larry"));
        accounts.Add(new Account("Moe", 2000));
        accounts.Add(new Account("Curly", 5000));

        AccountUtil.Display(accounts);
        AccountUtil.Deposit(accounts, 1000);
        AccountUtil.Withdraw(accounts, 2000);

        // Savings
        var savAccounts = new List<Account>();
        savAccounts.Add(new SavingsAccount("Default Savings", 0, 2));
        savAccounts.Add(new SavingsAccount("Superman", 1000, 3));
        savAccounts.Add(new SavingsAccount("Batman", 2000, 4));
        savAccounts.Add(new SavingsAccount("Wonderwoman", 5000, 5));

        AccountUtil.Display(savAccounts);
        AccountUtil.Deposit(savAccounts, 1000);
        AccountUtil.Withdraw(savAccounts, 2000);

        // Checking
        var checAccounts = new List<Account>();
        checAccounts.Add(new CheckingAccount("Default Checking", 0));
        checAccounts.Add(new CheckingAccount("Larry2", 500));
        checAccounts.Add(new CheckingAccount("Moe2", 2000));
        checAccounts.Add(new CheckingAccount("Curly2", 5000));

        AccountUtil.Display(checAccounts);
        AccountUtil.Deposit(checAccounts, 1000);
        AccountUtil.Withdraw(checAccounts, 2000);
        AccountUtil.Withdraw(checAccounts, 2000);

        // Trust
        var trustAccounts = new List<Account>();
        trustAccounts.Add(new TrustAccount("Default Trust", 0, 2));
        trustAccounts.Add(new TrustAccount("Superman2", 1000, 3));
        trustAccounts.Add(new TrustAccount("Batman2", 2000, 4));
        trustAccounts.Add(new TrustAccount("Wonderwoman2", 5000, 5));

        AccountUtil.Display(trustAccounts);
        AccountUtil.Deposit(trustAccounts, 1000);   
        AccountUtil.Deposit(trustAccounts, 6000);   
        AccountUtil.Withdraw(trustAccounts, 2000);  
        AccountUtil.Withdraw(trustAccounts, 3000); 
        AccountUtil.Withdraw(trustAccounts, 500);   
        AccountUtil.Withdraw(trustAccounts, 200);   

        Console.WriteLine();
    }

}

