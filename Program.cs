using Bank_Simulation.Handlers;
using Bank_Simulation.Models;
using Bank_Simulation.Services;
using System;


class Program
{
    static void Main()
    {
        ClientHandler clientHandler = new ClientHandler();
        AccountHandler accountHandler = new AccountHandler();
        PaymentHandler paymentHandler = new PaymentHandler();

        while (true)
        {
            Console.WriteLine("--- MENU ---");
            Console.WriteLine("1. Register Client");
            Console.WriteLine("2. Create Account");
            Console.WriteLine("3. Transfer Money");
            Console.WriteLine("4. Show History");
            Console.WriteLine("5. Deposit Money");
            Console.WriteLine("0. Exit");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    clientHandler.RegisterClient();
                    break;
                case "2":
                    accountHandler.CreateAccount();
                    break;
                case "3":
                    paymentHandler.Transfer();
                    break;
                case "4":
                    paymentHandler.ShowHistory();
                    break;
                case "5":
                    accountHandler.Deposit();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }    
}