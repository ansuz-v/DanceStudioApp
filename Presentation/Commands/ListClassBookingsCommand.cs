using DanceStudioApp.Infrastructure.Data;
using DanceStudioApp.Presentation.Helpers;

namespace DanceStudioApp.Presentation.Commands;

public class ListClassBookingsCommand : ICommand
{
    private readonly InMemoryDatabase _db;
    private readonly SimulationUI _appUI;

    public ListClassBookingsCommand(InMemoryDatabase db, SimulationUI appUI)
    {
        _db = db;
        _appUI = appUI;
    }

    public void Execute()
    {
        if (_db.DanceClasses.Count == 0)
        {
            Console.WriteLine("\n No dance classes added yet.");
            return;
        }

        var danceClass = MenuHelper.SelectFromList(_db.DanceClasses, "Select Dance Class");
        if (danceClass == null) return;

        _appUI.PrintClassBookings(danceClass);
    }
}