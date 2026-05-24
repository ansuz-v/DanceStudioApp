using DanceStudioApp.Infrastructure.Data;
using DanceStudioApp.Application.Services;
using DanceStudioApp.Presentation.Helpers;

namespace DanceStudioApp.Presentation.Commands;

public class CancelBookingCommand : ICommand
{
    private readonly InMemoryDatabase _db;
    private readonly SimulationUI _appUI;
    private readonly BookingService _bookingService;

    public CancelBookingCommand(InMemoryDatabase db, SimulationUI appUI, BookingService bookingService)
    {
        _db = db;
        _appUI = appUI;
        _bookingService = bookingService;
    }

    public void Execute()
    {
        if (_db.Customers.Count == 0 || _db.DanceClasses.Count == 0)
        {
            Console.WriteLine("\n No customers or dance classes available to cancel.");
            return;
        }

        var customer = MenuHelper.SelectFromList(_db.Customers, "Select Customer");
        if (customer == null) return;

        var danceClass = MenuHelper.SelectFromList(_db.DanceClasses, "Select Dance Class");
        if (danceClass == null) return;

        _appUI.SafeCancelClass(_bookingService, customer, danceClass);
    }
}