using Bank_Simulation.Data;
using Bank_Simulation.Models;
using Bank_Simulation.Services;
using System;

namespace Bank_Simulation.Handlers;

public class PaymentHandler
{
    private PaymentService paymentService = new PaymentService();
    public void Transfer()
    {
        Console.Write("From Account Number (e.g. 0000000001GEL): ");
        string fromAccountNo = Console.ReadLine().ToUpper();

        Console.Write("To Account Number (e.g. 0000000002GEL): ");
        string toAccountNo = Console.ReadLine().ToUpper();

        Console.Write("Amount: ");
        decimal amount = decimal.Parse(Console.ReadLine());

        // Находим аккаунты по AccountNo
        var from = Database.Accounts.FirstOrDefault(a => a.AccountNo == fromAccountNo);
        var to = Database.Accounts.FirstOrDefault(a => a.AccountNo == toAccountNo);

        if (from == null || to == null)
        {
            Console.WriteLine("Account not found");
            return;
        }

        Payment payment = new Payment
        {
            Id = Guid.NewGuid(),
            FromAccountId = from.Id,  // Берем Guid из найденного аккаунта
            ToAccountId = to.Id,
            Amount = amount,
            Currency = from.Currency,
            Purpose = "Transfer",
            CreatedOn = DateTime.Now
        };

        paymentService.Add(payment);
    }

    public void ShowHistory()
    {
        Console.Write("Account Number (e.g. 0000000001GEL): ");
        string accountNo = Console.ReadLine().ToUpper();

        var account = Database.Accounts.FirstOrDefault(a => a.AccountNo == accountNo);

        if (account == null)
        {
            Console.WriteLine("Account not found");
            return;
        }

        Console.Write("How many transactions: ");
        int count = int.Parse(Console.ReadLine());

        var history = paymentService.GetClientHistory(account.ClientId, count);

        foreach (var p in history)
        {
            Console.WriteLine($"{p.Amount} {p.Currency} | {p.CreatedOn}");
        }
    }
}
