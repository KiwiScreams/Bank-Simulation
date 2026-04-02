using Bank_Simulation.Data;
using Bank_Simulation.Interfaces;
using Bank_Simulation.Models;
using System;

namespace Bank_Simulation.Services;

public class PaymentService : IService<Payment>
{
    public void Add(Payment payment)
    {
        var from = Database.Accounts.FirstOrDefault(a => a.Id == payment.FromAccountId);
        var to = Database.Accounts.FirstOrDefault(a => a.Id == payment.ToAccountId);

        if (from == null || to == null)
        {
            Console.WriteLine("Account not found");
            return;
        }
        if (from.Currency != to.Currency)
        {
            Console.WriteLine("Currencies must match");
            return;
        }
        if (from.Balance < payment.Amount)
        {
            Console.WriteLine("Insufficient balance");
            return;
        }
        from.Balance -= payment.Amount;
        to.Balance += payment.Amount;
        Database.Payments.Add(payment);
        Console.WriteLine("Transfer successful");
    }

    public List<Payment> GetAll() => Database.Payments;

    public Payment GetById(Guid id) =>
        Database.Payments.FirstOrDefault(p => p.Id == id);

    public void Update(Payment item) 
    {
        Console.WriteLine("Payments cannot be updated :)");
    }

    public void Delete(Payment item)
    {
        Database.Payments.Remove(item);
    }

    public List<Payment> GetClientHistory(Guid clientId, int count)
    {
        var accounts = Database.Accounts
            .Where(a => a.ClientId == clientId)
            .Select(a => a.Id)
            .ToList();
        var result = new List<Payment>();
        foreach (var p in Database.Payments)
        {
            if (accounts.Contains(p.FromAccountId) ||
                accounts.Contains(p.ToAccountId))
            {
                result.Add(p);
            }
        }
        return result
            .OrderByDescending(p => p.CreatedOn)
            .Take(count)
            .ToList();
    }
}
