using DanceStudioApp.Domain.Entities;
using DanceStudioApp.Infrastructure.Data;
using DanceStudioApp.Application.Services;

namespace DanceStudioApp.Presentation.Commands;

public class RegisterCustomerCommand : ICommand
{
    private readonly InMemoryDatabase _db;
    private readonly SimulationUI _appUI;
    private readonly SubscriptionService _subscriptionService;

    public RegisterCustomerCommand(InMemoryDatabase db, SimulationUI appUI, SubscriptionService subscriptionService)
    {
        _db = db;
        _subscriptionService = subscriptionService;
        _appUI = appUI;
    }

    public void Execute()
    {
        Console.WriteLine("\n--- REGISTER NEW CUSTOMER ---");
        
        Console.Write("Enter Name: ");
        string name = Console.ReadLine() ?? "Unknown";

        Console.Write("Enter Email: ");
        string email = Console.ReadLine() ?? "unknown@email.com";

        var newCustomer = new Customer(name, email);
        
        var subscriptionAdded = _appUI.PromptForSubscriptionPurchase(newCustomer, _subscriptionService);
        
        _db.Customers.Add(newCustomer);
        if (!subscriptionAdded)
        {
            Console.WriteLine($"\n Customer '{name}' registered without a subscription.");
        }
    }
}