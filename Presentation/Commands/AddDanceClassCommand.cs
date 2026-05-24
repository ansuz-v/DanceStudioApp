using DanceStudioApp.Application.Observers;
using DanceStudioApp.Domain.Entities;
using DanceStudioApp.Application.Interfaces;
using DanceStudioApp.Infrastructure.Data;
using DanceStudioApp.Domain.Enums;
using DanceStudioApp.Domain.Factories;
using DanceStudioApp.Presentation.Helpers;

namespace DanceStudioApp.Presentation.Commands;

public class AddDanceClassCommand : ICommand
{
    private readonly InMemoryDatabase _db;
    private readonly INotificationService _notificationService;

    public AddDanceClassCommand(InMemoryDatabase db, INotificationService notificationService)
    {
        _db = db;
        _notificationService = notificationService;
    }

    public void Execute()
    {
        Console.WriteLine("\n--- ADDING NEW DANCE CLASS ---");

        Console.Write("Enter Class Name (e.g., Hip-Hop, Ballet): ");
        string title = Console.ReadLine() ?? "Unknown Class";

        int capacity = GetValidInt("Enter Capacity (e.g., 10): ");
        DateTime schedule = GetValidDateTime("Enter Date & Time (e.g., 2024-12-01 18:00): ");
        
        var availablePolicies = Enum.GetNames<CancellationPolicyType>().ToList();
        var selectedPolicyName = MenuHelper.SelectFromList(availablePolicies, "Select Cancellation Policy");
        var policyType = (selectedPolicyName != null)
        ? Enum.Parse<CancellationPolicyType>(selectedPolicyName)
        : CancellationPolicyType.Flexible;

        var concretePolicy = CancellationPolicyFactory.CreatePolicy(policyType);
        
        var danceClass = new DanceClass(title, capacity, schedule, concretePolicy);
        
        var waitlistObserver = new WaitlistObserver(_notificationService);
        danceClass.AddObserver(waitlistObserver);

        _db.DanceClasses.Add(danceClass);
        Console.WriteLine($"\n✅ Class '{title}' scheduled for {schedule:MMM dd, yyyy} with a {policyType} Cancellation Policy!");
    }

    private int GetValidInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int result) && result > 0)
                return result;
                
            Console.WriteLine(" Invalid input. Please enter a valid positive number.");
        }
    }

    private DateTime GetValidDateTime(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (DateTime.TryParse(Console.ReadLine(), out DateTime result) && result > DateTime.Now)
                return result;
                
            Console.WriteLine(" Invalid input. Please enter a valid future date/time.");
        }
    }
}