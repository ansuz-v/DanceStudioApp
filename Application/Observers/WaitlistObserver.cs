using DanceStudioApp.Application.Interfaces;
using DanceStudioApp.Domain.Entities;
using DanceStudioApp.Domain.Enums;
using DanceStudioApp.Domain.Interfaces;

namespace DanceStudioApp.Application.Observers;

public class WaitlistObserver : IClassObserver
{
    private readonly INotificationService _notificationService;

    public WaitlistObserver(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public void OnSpotOpened(DanceClass danceClass)
    {
        Booking? nextInLine = null;
        foreach (var booking in danceClass.Bookings)
        {
            if (booking.Status == BookingStatus.Waitlisted)
            {
                nextInLine = booking;
                break;
            }
        }

        if (nextInLine == null) return; 

        var customer = nextInLine.Customer;
        
        if (customer.ActiveSubscription != null && customer.ActiveSubscription.CanBook())
        {
            customer.ActiveSubscription.ConsumeCredit();
            nextInLine.UpdateStatus(BookingStatus.Confirmed);
            
            _notificationService.SendNotification(
                customer.Email, 
                $"Great news! A spot opened up in {danceClass.Name} and you have been automatically upgraded from the waitlist to Confirmed!"
            );
        }
        else
        {
            nextInLine.UpdateStatus(BookingStatus.Cancelled);
            _notificationService.SendNotification(
                customer.Email, 
                $"A spot opened in {danceClass.Name}, but your pass has expired or run out of credits. Your waitlist spot was cancelled."
            );

            OnSpotOpened(danceClass); 
        }
    }
}