using System;
namespace Bank_Simulation.Models;

public class Account
{
    public Guid Id = new Guid();
    public Guid ClientId;
    public string AccountNo;
    public string Currency;
    public decimal Balance;
    public DateTime CreatedOn = DateTime.Now;
}
