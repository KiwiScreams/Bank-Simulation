using Bank_Simulation.Data;
using Bank_Simulation.Models;
using Bank_Simulation.Services;
using System;

namespace Bank_Simulation.Handlers;
public class ClientHandler
{
    private ClientService clientService = new ClientService();
    public void RegisterClient()
    {
        Console.Write("First Name: ");
        string firstName = Console.ReadLine();

        Console.Write("Last Name: ");
        string lastName = Console.ReadLine();

        Console.Write("Private Number: ");
        string privateNumber = Console.ReadLine();
        if (Database.Clients.Any(c => c.PrivateNumber == privateNumber))
        {
            Console.WriteLine("A client with this Private Number already exists!");
            return;
        }

        Console.Write("Phone: ");
        string phone = Console.ReadLine();

        Client client = new Client
        {
            Id = Guid.NewGuid(),
            FirstName = firstName,
            LastName = lastName,
            PrivateNumber = privateNumber,
            PhoneNumber = phone,
            CreatedOn = DateTime.Now
        };

        clientService.Add(client);

        Console.WriteLine($"Client created. Id: {client.Id}");
    }
}
