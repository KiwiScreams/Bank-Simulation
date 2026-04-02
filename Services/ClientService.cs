using Bank_Simulation.Data;
using Bank_Simulation.Interfaces;
using Bank_Simulation.Models;
using System.Collections.Generic;
using System.Linq;
using System;

namespace Bank_Simulation.Services;
public class ClientService : IService<Client>
{
    public void Add(Client client)
    {
        Database.Clients.Add(client);
    }
    public List<Client> GetAll() => Database.Clients;
    public Client GetById(Guid id) => Database.Clients.FirstOrDefault(c => c.Id == id);
    public void Update(Client client)
    {
        var existing = GetById(client.Id);
        if (existing == null) return;

        existing.FirstName = client.FirstName;
        existing.LastName = client.LastName;
        existing.PhoneNumber = client.PhoneNumber;
    }
    public void Delete(Client client)
    {
        Database.Clients.Remove(client);
    }
}