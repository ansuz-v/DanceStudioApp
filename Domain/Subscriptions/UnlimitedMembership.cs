using DanceStudioApp.Domain.Interfaces;

namespace DanceStudioApp.Domain.Subscriptions;

public class UnlimitedMembership : ISubscription
{
    public string Description => "Unlimited Monthly Membership";
    public DateTime ExpiryDate { get; private set; }

    public UnlimitedMembership(DateTime expiryDate)
    {
        ExpiryDate = expiryDate;
    }

    public bool CanBook()
    {
        return DateTime.Now <= ExpiryDate;
    }

    public void ConsumeCredit() { /* Intentional No-Op */ }
    public void RefundCredit()  { /* Intentional No-Op */ }

    public string GetStatusReport()
    {
        return $"{Description} (expires on {ExpiryDate.ToShortDateString()})";
    }
}