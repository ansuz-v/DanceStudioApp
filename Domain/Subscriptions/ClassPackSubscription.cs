using DanceStudioApp.Domain.Interfaces;

namespace DanceStudioApp.Domain.Subscriptions;

public class ClassPackSubscription : ISubscription
{
    public string Description => $"{_totalClasses} Class Pack";
    public int RemainingCredits { get; private set; }
    public DateTime ExpiryDate { get; private set; }
    private readonly int _totalClasses;

    public ClassPackSubscription(int totalClasses, DateTime expiryDate)
    {
        _totalClasses = totalClasses;
        RemainingCredits = totalClasses;
        ExpiryDate = expiryDate;
    }

    public bool CanBook()
    {
        return RemainingCredits > 0 && DateTime.Now <= ExpiryDate;
    }

    public void ConsumeCredit()
    {
        RemainingCredits--;
    }

    public void RefundCredit()
    {
        RemainingCredits++;
    }

    public string GetStatusReport()
    {
        return $"{Description}: {RemainingCredits} credits left (expires on {ExpiryDate.ToShortDateString()})";
    }

}