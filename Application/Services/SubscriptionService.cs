using DanceStudioApp.Domain.Entities;
using DanceStudioApp.Domain.Factories;
using DanceStudioApp.Domain.Enums;

namespace DanceStudioApp.Application.Services;

public class SubscriptionService
{
    public void PurchaseSubscription(Customer customer, SubscriptionType type)
    {
        var subscription = SubscriptionFactory.CreateSubscription(type);
        customer.AssignSubscription(subscription);
    }
}