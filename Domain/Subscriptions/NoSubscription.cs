using DanceStudioApp.Domain.Interfaces;

namespace DanceStudioApp.Domain.Subscriptions;

public class NoSubscription : ISubscription
{
    public string Description => "No Subscription";
    public DateTime ExpiryDate { get; init; } = DateTime.MinValue; 

    public bool CanBook()
    {
        return false; 
    }

    public void ConsumeCredit() { /* Intentional No-Op */ }
    public void RefundCredit()  { /* Intentional No-Op */ }

    public string GetStatusReport() {
        return $"{Description}";
    }
}