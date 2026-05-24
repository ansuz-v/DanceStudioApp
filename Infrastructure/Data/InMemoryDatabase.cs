using DanceStudioApp.Domain.Entities;
using DanceStudioApp.Domain.Enums;
using DanceStudioApp.Domain.Factories;
using DanceStudioApp.Application.Observers;
using DanceStudioApp.Infrastructure.Notifications;

namespace DanceStudioApp.Infrastructure.Data;

public class InMemoryDatabase
{
    private static readonly Lazy<InMemoryDatabase> _instance = new(() => new InMemoryDatabase());
    public static InMemoryDatabase Instance => _instance.Value;

    private InMemoryDatabase()
    {
        SeedData();
    }

    public List<Customer> Customers { get; } = new();
    public List<DanceClass> DanceClasses { get; } = new();

    private void SeedData()
    {
        // Create a few diverse customers
        var customer1 = new Customer("Alice Smith", "alice@gmail.com");
        var customer2 = new Customer("Bob Jones", "bob@yahoo.com");
        var customer3 = new Customer("Charlie Brown", "charlie@outlook.com");

        // Buy some initial subscriptions for them via the factory
        customer1.AssignSubscription(SubscriptionFactory.CreateSubscription(SubscriptionType.EightClassPack));
        customer2.AssignSubscription(SubscriptionFactory.CreateSubscription(SubscriptionType.MonthlyUnlimited));

        // Add them to the list
        Customers.Add(customer1);
        Customers.Add(customer2);
        Customers.Add(customer3);

        // Schedule a few realistic dance classes
        var danceClass1 = new DanceClass(
            "Hip-Hop Intermediate", 
            10, 
            DateTime.Now.AddHours(1),
            CancellationPolicyFactory.CreatePolicy(CancellationPolicyType.Flexible)
        );

        var danceClass2 = new DanceClass(
            "Beginner Ballet", 
            15, 
            DateTime.Now.AddDays(1).Date.AddHours(10),
            CancellationPolicyFactory.CreatePolicy(CancellationPolicyType.Strict)
        );

        var danceClass3 = new DanceClass(
            "Salsa Masterclass", 
            2,
            DateTime.Now.AddDays(2).Date.AddHours(18),
            CancellationPolicyFactory.CreatePolicy(CancellationPolicyType.Strict)
        );

        var notificationService = new ConsoleNotificationService();
        var sharedWaitlistObserver = new WaitlistObserver(notificationService);
        
        danceClass1.AddObserver(sharedWaitlistObserver);
        danceClass2.AddObserver(sharedWaitlistObserver);
        danceClass3.AddObserver(sharedWaitlistObserver);

        DanceClasses.Add(danceClass1);
        DanceClasses.Add(danceClass2);
        DanceClasses.Add(danceClass3);
    }
}