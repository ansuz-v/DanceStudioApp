using DanceStudioApp.Infrastructure.Data;

namespace DanceStudioApp.Presentation.Commands;

public class ListClassesCommand : ICommand
{
    private readonly InMemoryDatabase _db;
    private readonly SimulationUI _appUI;

    public ListClassesCommand(InMemoryDatabase db, SimulationUI appUI)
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

        _appUI.PrintDanceClassList(_db.DanceClasses);
    }
}