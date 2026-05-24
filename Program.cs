using DanceStudioApp.Application.Services;
using DanceStudioApp.Application.Interfaces;
using DanceStudioApp.Infrastructure.Notifications;
using DanceStudioApp.Infrastructure.Data;
using DanceStudioApp.Presentation;
using DanceStudioApp.Presentation.Commands;

Console.WriteLine("=============================================");
Console.WriteLine(" DANCE STUDIO BOOKING SYSTEM SIMULATION ");
Console.WriteLine("=============================================\n");

var db = InMemoryDatabase.Instance; //Boots up with some sample entities
INotificationService notificationService = new ConsoleNotificationService();
var bookingService = new BookingService(notificationService);
var subscriptionService = new SubscriptionService();
var appUI = new SimulationUI();
var commandFactory = new CommandFactory(db, appUI, bookingService, subscriptionService, notificationService);

while (true)
{
    Console.WriteLine("\n===== DANCE STUDIO MENU =====");
    Console.WriteLine($"| {"1. Register customer",-25} |"); 
    Console.WriteLine($"| {"2. Add Dance class",-25} |");
    Console.WriteLine($"| {"3. Book a class",-25} |"); 
    Console.WriteLine($"| {"4. Cancel booking",-25} |");
    Console.WriteLine($"| {"5. List customers info",-25} |"); 
    Console.WriteLine($"| {"6. List dance classes",-25} |");
    Console.WriteLine($"| {"7. List class bookings",-25} |");
    Console.WriteLine($"| {"8. Exit",-25} |");

    var choice = Console.ReadLine() ?? "";
    if (choice == "8")
    {
        break;
    }

    var command = commandFactory.GetCommand(choice);
    if (command != null)
    {
        command.Execute();
    }
    else {
        Console.WriteLine("\n Invalid option or command not yet implemented.");
    }

    Console.WriteLine("\nPress any key to return to the main menu...");
    Console.ReadKey();
}