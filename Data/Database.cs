using Bank_Simulation.Models;
using System;

namespace Bank_Simulation.Data;

public static class Database
{
    public static List<Client> Clients = new List<Client>();
    public static List<Account> Accounts = new List<Account>();
    public static List<Payment> Payments = new List<Payment>();
}
