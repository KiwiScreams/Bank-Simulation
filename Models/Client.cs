using System;

namespace Bank_Simulation.Models;

public class Client
{
    public Guid Id = new Guid();
    public string FirstName;
    public string LastName;
    public string PrivateNumber;
    public string PhoneNumber;
    public DateTime CreatedOn = DateTime.Now;
}
