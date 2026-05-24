using DanceStudioApp.Application.Services;
using DanceStudioApp.Infrastructure.Data;
using DanceStudioApp.Application.Interfaces;

namespace DanceStudioApp.Presentation.Commands;

public class CommandFactory
{
    private readonly InMemoryDatabase _db;
    private readonly SimulationUI _appUI;
    private readonly BookingService _bookingService;
    private readonly SubscriptionService _subscriptionService;
    private readonly INotificationService _notificationService;

    public CommandFactory(
        InMemoryDatabase db, 
        SimulationUI appUI, 
        BookingService bookingService, 
        SubscriptionService subscriptionService, 
        INotificationService notificationService)
    {
        _db = db;
        _appUI = appUI;
        _bookingService = bookingService;
        _subscriptionService = subscriptionService;
        _notificationService = notificationService;
    }

    public ICommand? GetCommand(string choice)
    {
        return choice switch
        {
            "1" => new RegisterCustomerCommand(_db, _appUI, _subscriptionService),
            "2" => new AddDanceClassCommand(_db, _notificationService),
            "3" => new BookClassCommand(_db, _appUI, _bookingService, _subscriptionService),
            "4" => new CancelBookingCommand(_db, _appUI, _bookingService),
            "5" => new ListCustomersInfoCommand(_db, _appUI),
            "6" => new ListClassesCommand(_db, _appUI),
            "7" => new ListClassBookingsCommand(_db, _appUI),
            _ => null
        };
    }
}