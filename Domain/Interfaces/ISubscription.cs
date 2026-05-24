namespace DanceStudioApp.Domain.Interfaces;

public interface ISubscription
{
    string Description { get; }
    DateTime ExpiryDate { get; }
    bool CanBook();
    void ConsumeCredit();
    void RefundCredit();
    string GetStatusReport();
}