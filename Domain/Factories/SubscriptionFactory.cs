using DanceStudioApp.Domain.Enums;
using DanceStudioApp.Domain.Interfaces;
using DanceStudioApp.Domain.Subscriptions;

namespace DanceStudioApp.Domain.Factories;

public static class SubscriptionFactory
{
    public static ISubscription CreateSubscription(SubscriptionType type)
    {
        DateTime standardExpiry = DateTime.Now.AddMonths(1);

        return type switch
        {
            SubscriptionType.SingleDropIn => new ClassPackSubscription(1, standardExpiry),
            SubscriptionType.EightClassPack => new ClassPackSubscription(8, standardExpiry),
            SubscriptionType.MonthlyUnlimited => new UnlimitedMembership(standardExpiry),
            _ => throw new ArgumentException($"Subscription type '{type}' is not supported by this factory.")
        };
    }
}