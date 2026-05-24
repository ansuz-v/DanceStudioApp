namespace DanceStudioApp.Application.Interfaces;

public interface INotificationService
{
    void SendNotification(string recipientEmail, string message);
}