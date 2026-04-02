using Bank_Simulation.Data;
using Bank_Simulation.Interfaces;
using Bank_Simulation.Models;
using System;

namespace Bank_Simulation.Services;

public class AccountService : IService<Account>
{
    private static int counter = 1;
    private string GenerateAccountNo(string currency)
    {
        return counter++.ToString("D10") + currency;
    }
    public void Add(Account account)
    {
        account.AccountNo = GenerateAccountNo(account.Currency.ToUpper());
        Database.Accounts.Add(account);
    }
    public List<Account> GetAll() => Database.Accounts;
    public Account GetById(Guid id) => Database.Accounts.FirstOrDefault(a => a.Id == id);
    public void Update(Account account)
    {
        var existing = GetById(account.Id);
        if (existing == null) return;

        existing.Balance = account.Balance;
    }
    public void Delete(Account account)
    {
        Database.Accounts.Remove(account);
    }
}
