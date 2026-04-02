using System;

namespace Bank_Simulation.Models;

public class Payment
{
    public Guid Id = new Guid();
    public Guid FromAccountId;
    public Guid ToAccountId;
    public decimal Amount;
    public string Currency;
    public string Purpose;
    public DateTime CreatedOn = DateTime.Now;
}
