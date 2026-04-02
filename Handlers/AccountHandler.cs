using Bank_Simulation.Data;
using Bank_Simulation.Models;
using Bank_Simulation.Services;
using System;

namespace Bank_Simulation.Handlers;

public class AccountHandler
{
    private AccountService accountService = new AccountService();
    public void CreateAccount()
    {
        Console.Write("Client Id: ");
        if (!Guid.TryParse(Console.ReadLine(), out Guid clientId))
        {
            Console.WriteLine("Invalid Client ID format. Please enter a valid GUID.");
            return;
        }

        Console.Write("Currency (GEL/USD): ");
        string currency = Console.ReadLine().ToUpper();

        if (currency != "GEL" && currency != "USD")
        {
            Console.WriteLine("Invalid currency. Please enter GEL or USD.");
            return;
        }


        Account account = new Account
        {
            ClientId = clientId,
            Currency = currency,
            Balance = 0,
            CreatedOn = DateTime.Now
        };

        accountService.Add(account);

        Console.WriteLine($"Account created: {account.AccountNo}");
    }
    public void Deposit()
    {
        Console.Write("Account Number (e.g. 0000000001GEL): ");
        string accountNo = Console.ReadLine().ToUpper();

        Account account = Database.Accounts.FirstOrDefault(a => a.AccountNo == accountNo);

        if (account == null)
        {
            Console.WriteLine("Account not found!");
            return;
        }

        Console.Write("Amount to deposit: ");
        decimal amount = decimal.Parse(Console.ReadLine());

        account.Balance += amount;
        Console.WriteLine($"Deposit successful! New balance: {account.Balance} {account.Currency}");
    }
}
