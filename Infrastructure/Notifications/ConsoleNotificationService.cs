using DanceStudioApp.Application.Interfaces;

namespace DanceStudioApp.Infrastructure.Notifications;

public class ConsoleNotificationService : INotificationService
{
    public void SendNotification(string recipientEmail, string message)
    {
        Console.WriteLine($"[NOTIFICATION SENT TO {recipientEmail}]: {message}");
    }
}