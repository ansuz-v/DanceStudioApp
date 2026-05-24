using DanceStudioApp.Domain.Interfaces;

namespace DanceStudioApp.Domain.Policies;

public class StrictCancellationPolicy : ICancellationPolicy
{
    public bool IsEligibleForCreditRefund(DateTime classTime, DateTime cancellationTime)
    {
        TimeSpan noticeGiven = classTime - cancellationTime;

        if (noticeGiven.TotalHours < 24)
        {
            return false; 
        }

        return true; 
    }
}