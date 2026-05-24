using DanceStudioApp.Domain.Interfaces;

namespace DanceStudioApp.Domain.Policies;

public class FlexibleCancellationPolicy : ICancellationPolicy
{
    public bool IsEligibleForCreditRefund(DateTime classTime, DateTime cancellationTime)
    {
        TimeSpan noticeGiven = classTime - cancellationTime;

        if (noticeGiven.TotalHours < 2)
        {
            return false;
        }

        return true;
    }
}