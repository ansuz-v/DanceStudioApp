namespace DanceStudioApp.Domain.Interfaces;

public interface ICancellationPolicy
{
    bool IsEligibleForCreditRefund(DateTime classTime, DateTime cancellationTime);
}