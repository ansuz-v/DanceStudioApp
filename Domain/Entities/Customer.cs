using DanceStudioApp.Domain.Interfaces;
using DanceStudioApp.Domain.Subscriptions;

namespace DanceStudioApp.Domain.Entities;

public class Customer
{
    private static int _idCounter = 0;
    public int Id { get; init; }
    public string Name { get; private set; }
    public string Email { get; private set; }
    public ISubscription ActiveSubscription { get; private set; }

    public Customer(string name, string email)
    {
        _idCounter++;
        Id = _idCounter;
        Name = name;
        Email = email;
        ActiveSubscription = new NoSubscription();
    }

    public void AssignSubscription(ISubscription subscription)
    {
        ActiveSubscription = subscription;
    }

    public override string ToString() => $"{Name} (ID: {Id})";
}