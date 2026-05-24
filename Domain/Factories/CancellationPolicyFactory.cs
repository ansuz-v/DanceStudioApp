using DanceStudioApp.Domain.Enums;
using DanceStudioApp.Domain.Interfaces;
using DanceStudioApp.Domain.Policies;

namespace DanceStudioApp.Domain.Factories;

public static class CancellationPolicyFactory
{
    public static ICancellationPolicy CreatePolicy(CancellationPolicyType type)
    {
        return type switch
        {
            CancellationPolicyType.Flexible => new FlexibleCancellationPolicy(),
            CancellationPolicyType.Strict => new StrictCancellationPolicy(),
            _ => throw new ArgumentException("Unknown policy type")
        };
    }
}