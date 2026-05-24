using DanceStudioApp.Infrastructure.Data;
using DanceStudioApp.Application.Services;
using DanceStudioApp.Presentation.Helpers;
using DanceStudioApp.Domain.Subscriptions;

namespace DanceStudioApp.Presentation.Commands;

public class BookClassCommand : ICommand
{
    private readonly InMemoryDatabase _db;
    private readonly SimulationUI _appUI;
    private readonly BookingService _bookingService;
    private readonly SubscriptionService _subscriptionService;

    public BookClassCommand(
        InMemoryDatabase db, 
        SimulationUI appUI, 
        BookingService bookingService, 
        SubscriptionService subscriptionService)
    {
        _db = db;
        _bookingService = bookingService;
        _subscriptionService = subscriptionService;
        _appUI = appUI;
    }

    public void Execute()
    {
        if (_db.Customers.Count == 0 || _db.DanceClasses.Count == 0)
        {
            Console.WriteLine("\n No customers or dance classes available to book.");
            return;
        }

        var customer = MenuHelper.SelectFromList(_db.Customers, "Select Customer");
        if (customer == null) return;

        if (customer.ActiveSubscription is NoSubscription)
        {
            Console.WriteLine($"\n {customer.Name} does not have an active subscription.");
            var purchased =_appUI.PromptForSubscriptionPurchase(customer, _subscriptionService);

            if (!purchased)
            {
                Console.WriteLine("Booking aborted.");
                return; 
            }
        }

        var danceClass = MenuHelper.SelectFromList(_db.DanceClasses, "Select Dance Class");
        if (danceClass == null) return;

        _appUI.SafeBookClass(_bookingService, customer, danceClass);
    }
}