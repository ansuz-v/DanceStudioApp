using DanceStudioApp.Infrastructure.Data;

namespace DanceStudioApp.Presentation.Commands;

public class ListCustomersInfoCommand : ICommand
{
    private readonly InMemoryDatabase _db;
    private readonly SimulationUI _appUI;

    public ListCustomersInfoCommand(InMemoryDatabase db, SimulationUI appUI)
    {
        _db = db;
        _appUI = appUI;
    }

    public void Execute()
    {
        if (_db.Customers.Count == 0)
        {
            Console.WriteLine("\n No customers registered yet.");
            return;
        }

        _appUI.PrintCustomerBalances(_db.Customers);
    }
}